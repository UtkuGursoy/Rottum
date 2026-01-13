using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.IO;
using UnityEngine.UI;
using TMPro;

public class TestStatisticsButton : MonoBehaviour
{

    public Slider progressBar;
    public TMP_Text progressText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void onTestStatsButtonPressed()
    {
        var (client1, client2) = PlayerManager.Instance.GetTwoPlayerClientIds();
        GameBoard.Instance.Initialize(client1, client2);
        StartCoroutine(RunAllSimulations());
    }


    private IEnumerator RunAllSimulations()
    {
        CardBase.CardClass[] classes = new CardBase.CardClass[]
        {
        CardBase.CardClass.Paladin,
        CardBase.CardClass.RockandRoll,
        CardBase.CardClass.Rogue,
        CardBase.CardClass.Wizard,
        CardBase.CardClass.Trash,
        CardBase.CardClass.Zoologist,
        CardBase.CardClass.Chef,
        CardBase.CardClass.Botanist,
        };

        var matchResults = new Dictionary<(CardBase.CardClass, CardBase.CardClass), (int score1, int score2)>();
        int TOTAL_RUNS = 20000;
        int BATCH_SIZE = 20;

        int TOTAL_MATCHUPS = (classes.Length * (classes.Length - 0));
        int matchupsCompleted = 0;

        for (int c1 = 0; c1 < classes.Length; c1++)
        {
            for (int c2 = 0; c2 < classes.Length; c2++)
            {
                // Loop through all the classes

                int runsSoFar = 0;
                var class1 = classes[c1];
                var class2 = classes[c2];


                while (runsSoFar < TOTAL_RUNS)
                {
                    // Initialize decks with fresh randomization
                    var player1 = PlayerManager.Instance.AllPlayers[0];
                    var player2 = PlayerManager.Instance.AllPlayers[1];

                    player1.PlayerState.SetDeckServerRpc(class1);
                    player2.PlayerState.SetDeckServerRpc(class2);

                    // Reset match scores before batch
                    GameBoard.Instance.player1MatchScore.Value = 0;
                    GameBoard.Instance.player0MatchScore.Value = 0;

                    // Run a batch of games, capped to BATCH_SIZE or remaining runs
                    int batchRuns = Mathf.Min(BATCH_SIZE, TOTAL_RUNS - runsSoFar);

                    for (int i = 0; i < batchRuns; i++)
                    {
                        PlayerManager.Instance.LocalHumanPlayer.MakeRandomMove();
                        PlayerManager.Instance.LocalHumanPlayer.SubmitLocalMoves(true);
                        GameManager.Instance.clientReadyToSeeResult(true);
                        GameManager.Instance.nextRoundRequest(true);

                    }

                    // Add batch results to the total results (assuming these scores accumulate)
                    int scorePlayer1 = GameBoard.Instance.GetMatchScoreForClient(player1.clientID);
                    int scorePlayer2 = GameBoard.Instance.GetMatchScoreForClient(player2.clientID);

                    // Accumulate into matchResults dictionary, add to previous scores if any
                    if (matchResults.TryGetValue((class1, class2), out var prevScores))
                    {
                        matchResults[(class1, class2)] = (prevScores.score1 + scorePlayer1, prevScores.score2 + scorePlayer2);
                    }
                    else
                    {
                        matchResults[(class1, class2)] = (scorePlayer1, scorePlayer2);
                    }

                    runsSoFar += batchRuns;

                    if (runsSoFar % 3000 == 0 || runsSoFar == TOTAL_RUNS)
                    {
                        float matchupProgress = (float)runsSoFar / TOTAL_RUNS;
                        float overallProgress = (matchupsCompleted + matchupProgress) / TOTAL_MATCHUPS;
                        UpdateProgressUI(overallProgress);
                        yield return null;
                    }


                }
                matchupsCompleted++;

            }
        }
        var rowsWithAverages = new List<(CardBase.CardClass cardClass, float avgWinRate, string rowCsv)>();

        for (int row = 0; row < classes.Length; row++)
        {
            var rowClass = classes[row];
            float winRateSum = 0f;
            int validMatchups = 0;

            var rowBuilder = new StringBuilder();
            rowBuilder.Append(rowClass.ToString());
            rowBuilder.Append(",");

            for (int col = 0; col < classes.Length; col++)
            {
                var colClass = classes[col];
                var key = (rowClass, colClass);

                if (matchResults.TryGetValue(key, out var scores))
                {
                    int wins1 = scores.score1;
                    int wins2 = scores.score2;
                    float winPercent = (float)wins1 / (wins1 + wins2) * 100f;

                    winRateSum += winPercent;
                    validMatchups++;

                    rowBuilder.Append($"{winPercent:F2}% ({wins1} v {wins2})");
                }
                else
                {
                    rowBuilder.Append("");
                }

                if (col < classes.Length - 1)
                    rowBuilder.Append(",");
            }

            float average = validMatchups > 0 ? winRateSum / validMatchups : 0f;
            rowBuilder.Append($",{average:F2}%");
            rowsWithAverages.Add((rowClass, average, rowBuilder.ToString()));
        }

        // Sort rows by average winrate descending
        rowsWithAverages.Sort((a, b) => b.avgWinRate.CompareTo(a.avgWinRate));

        // Create and save CSV
        var csv = new StringBuilder();
        csv.Append(",");
        for (int i = 0; i < classes.Length; i++)
        {
            csv.Append(classes[i].ToString());
            csv.Append(",");
        }
        csv.AppendLine("Average");

        foreach (var row in rowsWithAverages)
        {
            csv.AppendLine(row.rowCsv);
        }

        string baseFolder = Path.Combine(Application.dataPath, "GameStatistics");
        if (!Directory.Exists(baseFolder))
            Directory.CreateDirectory(baseFolder);

        int runNumber = 1;
        while (Directory.Exists(Path.Combine(baseFolder, $"Run{runNumber}")))
        {
            runNumber++;
        }
        string runFolder = Path.Combine(baseFolder, $"Run{runNumber}");
        Directory.CreateDirectory(runFolder);

        string matchResultsPath = Path.Combine(runFolder, "MatchResults.csv");
        string cardStatsPath = Path.Combine(runFolder, "CardStatistics.csv");

        File.WriteAllText(matchResultsPath, csv.ToString());
        CardStatsManager.ExportToCSV(cardStatsPath);
    }
    


    void UpdateProgressUI(float progress) // progress in [0, 1]
    {
        if (progressBar != null)
            progressBar.value = progress;

        if (progressText != null)
            progressText.text = $"Progress: {(progress * 100f):F2}%";
    }


}

