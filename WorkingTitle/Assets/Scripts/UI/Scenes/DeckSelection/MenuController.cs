using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class MenuController : MonoBehaviour
{
    public static MenuController instance;

    public int NumOfCardsToSpawn = 15;

    [SerializeField] private GameObject _canvasObj;
    [SerializeField] private GameObject _cardToSpawn;
    [SerializeField] private Transform _cardParentTransform;
    [SerializeField] private GridLayoutGroup _group;

    [HideInInspector] public List<GameObject> Cards = new List<GameObject>();

    [SerializeField] private InputPromptUI inputPromptUI;

    [Header("Deck Preview")]
    [SerializeField] private Transform _baseParentTransform;
    [SerializeField] private int _baseCount = 6;

    [Header("Card Scales")]
    [SerializeField] private float _baseCardsScale = 1.4f;  
    [SerializeField] private float _scrollCardsScale = 1.9f;

    [Header("Fixed Base Positions")]
    [SerializeField] private RectTransform[] baseCardSlots;  // drag in Slot0…Slot4 here
    [SerializeField] private TutorialController tutorial;
    [SerializeField] private RandomWordAnimator randomWordAnimator;

    public List<GameObject> BaseCards { get; private set; } = new List<GameObject>();

    private class PreviewJob
    {
        public CardUIDeckSelection ui;
        public int oldId;
        public bool requested;
        public bool ready;
        public int newId;
        public string url;
    }
    private List<PreviewJob> _jobs = new List<PreviewJob>();

    private bool _confirmed;
    
    public bool IsMenuOpen { get; private set; }

    private bool _cardsHaveSpawned;

    public GameObject LastCardSelected { get; set; }

    public int LastSelectedIndex { get; set; }

    private PlayerState localPS;
    private PlayerState otherPS;

    private int lastSentimentScore = 0; 

    private bool _tagsNeedRefresh = false;

    private bool _tutorialDone = false;

    void Start()
    {
        tutorial.OnTutorialComplete += HandleTutorialDone;
    }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

        tutorial.gameObject.SetActive(true);
    }

    void HandleTutorialDone()
    {
        getPlayers();
        _canvasObj.SetActive(false);
        inputPromptUI.gameObject.SetActive(true);
        inputPromptUI.Initialize(OnPromptReceived);
        ToggleMenu();
        _tutorialDone = true;
    }

    private void Update()
    {

        if (EventSystem.current.currentSelectedGameObject == null && LastCardSelected != null && _tutorialDone)
        {
            if (UserInput.MoveInput.x > 0)
            {
                int add = CalculateXAddition(1);
                HandleNextCardSelection(add);
            }

            else if (UserInput.MoveInput.x < 0)
            {
                int add = CalculateXAddition(-1);
                HandleNextCardSelection(add);
            }

            else if (UserInput.MoveInput.y > 0)
            {
                int add = CalculateYAddition(1);
                HandleNextCardSelection(add);
            }

            else if (UserInput.MoveInput.y < 0)
            {
                int add = CalculateYAddition(-1);
                HandleNextCardSelection(add);
            }
        }
    }

    private void HandleNextCardSelection(int additon)
    {
        int newIndex = LastSelectedIndex + additon;
        if (newIndex < 0)
        {
            EventSystem.current.SetSelectedGameObject(LastCardSelected);
        }
        else
        {
            EventSystem.current.SetSelectedGameObject(Cards[newIndex]);
        }

    }

    private int CalculateXAddition(int direction)
    {
        Vector2Int count = GridLayoutGroupHelper.Size(_group);
        if (direction > 0)
        {
            if (LastSelectedIndex % count.x == count.x - 1)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }

        if (direction < 0)
        {
            if (LastSelectedIndex % count.x == 0)
            {
                return 0;
            }
            else
            {
                return -1;
            }
        }

        return 0;
    }


    private int CalculateYAddition(int direction)
    {
        if (direction > 0)
        {
            Vector2Int count = GridLayoutGroupHelper.Size(_group);
            if (LastSelectedIndex % count.x < 0)
            {
                return 0;
            }
            else
            {
                return -count.x;
            }
        }

        else if (direction < 0)
        {
            Vector2Int count = GridLayoutGroupHelper.Size(_group);
            if (LastSelectedIndex % count.x > Cards.Count)
            {
                return 0;
            }
            else
            {
                return count.x;
            }
        }

        return 0;
    }

    private void OnPromptReceived(string promptText, string randomWord)
    {

        var dto = new ScoreRequestDTO(promptText, randomWord);

        HttpManager.Instance.StartScorePrompt(
           dto,
           onJobCreated: jobId =>
           {
               HttpManager.Instance.PollJobUntilDone<ScoreStatusResponseDTO>(
                   jobEndpoint: "score_status",
                   jobId:       jobId,
                   onDone:      status => HandleScoreResult(status),
                   onError:     err    => Debug.LogError("🔴 Score polling failed: " + err),
                   pollInterval: 2.0f
               );
           },
           onError: err => Debug.LogError("🔴 StartScore failed: " + err)
        );

        _confirmed = true;

        // only now do we flip on spinners for all preview cards
        foreach (var job in _jobs)
        {
           job.ui.ToggleOnSpinner();

           // if already ready, swap instantly
           if (job.ready)
               FinishSwap(job);
        }
    }
    
    // Replace HandleScoreResult with:
    private void HandleScoreResult(ScoreStatusResponseDTO status)
    {
        Debug.Log("🟢 Score done! Result: " + status.score);

        var digits = new string(status.score.Where(char.IsDigit).ToArray());
        if (!int.TryParse(digits, out lastSentimentScore))
        {
            Debug.LogWarning($"Could not parse sentiment '{status.score}', defaulting to 0.");
            lastSentimentScore = 0;
        }

        inputPromptUI.ShowResult(lastSentimentScore);

        Debug.Log("Last Sentiment Score: " + lastSentimentScore);

        var baseIds = BaseCards
        .Select(go => go.GetComponent<CardUIDeckSelection>().instanceID)
        .ToHashSet();

        var editableList = new List<CardData>();
        foreach (var cd in localPS.deck)
            if (baseIds.Contains(cd.instanceID))
                editableList.Add(cd);
        var editableCards = editableList.ToArray();


        // build your DTOs, using the scored prompt as 'prompt'
        var cardDtos = editableCards
            .Select(cd => new CardDTO(
                status.user_input,
                cd.cardName.ToString(),
                cd.instanceID.ToString(),
                cd.cardClass.ToString(),
                cd.cardType.ToString()
            ))
            .ToArray();

        var requestDto = new TagMatchRequestDTO(cardDtos);

        HttpManager.Instance.StartTagMatch(
            requestDto,
            onJobCreated: jobId =>
            {
                HttpManager.Instance.PollJobUntilDone<TagStatusResponseDTO>(
                    jobEndpoint: "tag_status",
                    jobId:       jobId,
                    onDone:      HandleMatchResult,
                    onError:     err => Debug.LogError("🔴 Tag match polling failed: " + err),
                    pollInterval: 2.0f
                );
            },
            onError: err => Debug.LogError("🔴 StartTagMatch failed: " + err)
        );
    }

    private void HandleMatchResult(TagStatusResponseDTO status)
    {
        if (status.status == "done" && status.result != null)
        {
            int sentimentScore = lastSentimentScore;  

            foreach (var res in status.result)
            {
                var tagScores = res.tags
                    .Select(t => (t.tag, t.score))
                    .ToList();

                var cardInstanceID = new FixedString64Bytes(res.cardId);

                localPS.SubmitSentimentCardModification(
                    cardInstanceID,
                    sentimentScore,
                    tagScores
                );

                Debug.Log($"Submitted sentiment for {res.cardId}: score={sentimentScore}, tags={string.Join(", ", tagScores.Select(ts => $"{ts.tag}({ts.score})"))}");
            }

            // schedule a one‐off refresh
            if (!_tagsNeedRefresh)
            {
                _tagsNeedRefresh = true;
                StartCoroutine(DelayedTagRefresh());
            }
        }
        else if (status.status == "error")
        {
            Debug.LogError("TagMatch error: " + status.message);
        }
    }

    // 3) Add the coroutine that waits and then refreshes tags:
    private IEnumerator DelayedTagRefresh()
    {
        yield return new WaitForSeconds(0.1f);
        _tagsNeedRefresh = false;

        // refresh tags on all BaseCards
        foreach (var go in BaseCards)
        {
            var ui = go.GetComponent<CardUIDeckSelection>();
            CardData cd = default;
            bool found = false;
            foreach (var card in localPS.deck)
            {
                if (card.instanceID.ToString() == ui.instanceID.ToString())
                {
                    cd = card;
                    found = true;
                    break;
                }
            }
            if (found)
                ui.RefreshCard(cd);
        }
    }


    private void ToggleMenu()
    {
        if (IsMenuOpen)
        {
            _canvasObj?.SetActive(false);
            IsMenuOpen = false;
        }
        else
        {
            _canvasObj?.SetActive(true);
            IsMenuOpen = true;
        }

        if (!_cardsHaveSpawned)
        {
            SpawnCards();
            SpawnBaseCards();
            randomWordAnimator.StartAnimation();
        }
    }

    private void SpawnCards()
    {
        if (localPS.deck.Count == 0)
        {
            Debug.LogWarning("No cards in hand to spawn.");
            return;
        }

        for (int i = 0; i < localPS.deck.Count; i++)
        {
            GameObject card = Instantiate(_cardToSpawn, _cardParentTransform);
    
            Cards.Add(card);

            CardUIDeckSelection cardUI = card.GetComponent<CardUIDeckSelection>();
            if (cardUI != null)
            {
                cardUI.SetCardData(localPS.deck[i]);
                cardUI.ApplyScale(_scrollCardsScale);
            }
            else
            {
                Debug.LogWarning("Card prefab is missing a CardUIDeckSelection script!");
            }

            if (i == 0)
            {
                EventSystem.current.SetSelectedGameObject(card);
            }
        }

        _cardsHaveSpawned = true;
    }
    private void SpawnBaseCards()
    {
        // clear out old...
        foreach (var go in BaseCards) Destroy(go);
        BaseCards.Clear();
        _jobs.Clear();
        _confirmed = false;

        int added = 0;
        foreach (var data in localPS.deck)
        {
            if (data.editability == CardEditability.ByBatchPhase
            && added < _baseCount
            && added < baseCardSlots.Length)
            {

                var card = Instantiate(_cardToSpawn, _canvasObj.transform, worldPositionStays: false);
                var rt = card.GetComponent<RectTransform>();

                rt.anchoredPosition = baseCardSlots[added].anchoredPosition;

                var baseObj = card.GetComponent<CardUIObject>();
                baseObj.ApplyScale(_baseCardsScale);

                var ui = card.GetComponent<CardUIDeckSelection>();
                ui.SetCardData(data);

                BaseCards.Add(card);
                
                var job = new PreviewJob { ui = ui, oldId = data.imgID };
                _jobs.Add(job);
                RequestNewArt(job);

                added++;
            }
            if (added >= _baseCount) break;
        }
    }


    private void RequestNewArt(PreviewJob job)
    {
        job.requested = true;

        var dto = new FetchImageRequestDTO(job.oldId, RandomWords.Instance.GetRandomWord());
        // kick off:
        HttpManager.Instance.StartFetchImage(dto, jobId =>
        {
            HttpManager.Instance.PollJobUntilDone<FetchStatusResponseDTO>(
                "status", jobId,
                onDone: status =>
                {
                    job.ready = true;
                    job.newId = int.Parse(status.new_id);
                    job.url   = status.url;

                    ImageDownloadService.Instance.Download(
                        status.new_id,
                        status.url,
                        (newId, tex) =>
                        {
                            // make sure the folder exists
                            var dir = Path.Combine(Application.temporaryCachePath, "cardArtLambda");
                            Directory.CreateDirectory(dir);

                            // write out the PNG
                            var path = Path.Combine(dir, $"{newId}.png");
                            File.WriteAllBytes(path, tex.EncodeToPNG());

                            if (_confirmed)
                                FinishSwap(job);
                        }
                    );
                },
                onError: err => Debug.LogError($"Polling failed: {err}")
            );
        },
        onError: err => Debug.LogError($"StartFetch failed: {err}")
        );

    }


    private void FinishSwap(PreviewJob job)
    {
        job.ui.SwapImage(job.newId);
        job.ui.ToggleOffSpinner();
    }


    private bool getPlayers()
    {
        localPS = PlayerManager.Instance.LocalHumanPlayer.PlayerState;

        if (localPS == null)
        {
            return false;
        }

        PlayerState[] allStates = UnityEngine.Object.FindObjectsByType<PlayerState>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        foreach (var ps in allStates)
        {
            if (ps != localPS)
            {
                otherPS = ps;
                break;
            }
        }

        if (otherPS == null)
        {
            return false;
        }

        return true;
    }
}
