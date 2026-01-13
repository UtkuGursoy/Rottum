using System.Linq;
using TMPro;
using UnityEngine;
using Unity.Netcode;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine.Splines;
using DG.Tweening;
using System.Collections;
using Unity.Services.Lobbies.Models;
using UnityEngine.UI;
using Unity.Collections.LowLevel.Unsafe;

#if UNITY_EDITOR
using UnityEditor.PackageManager;
#endif
using Unity.VisualScripting;

public class BalleUIObject : MonoBehaviour
{
    public static BalleUIObject Instance { get; private set; }

    [Header("Hand / Cards")]
    [Tooltip("Drag your CardUIObject prefab here (the one with the CardUIObject script).")]
    [SerializeField] private int maxHandSize;
    [SerializeField] private GameObject cardUIObjectPrefab = null;
    [SerializeField] private RectTransform handContainer = null;
    [SerializeField] private SplineContainer splineContainer;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform deathPoint;

    [SerializeField] private Transform localPlayerHitPoint;
    [SerializeField] private Transform opponentPlayerHitPoint;

    [SerializeField] private TMP_Text playerGivenDamage;
    [SerializeField] private TMP_Text opponentGivenDamage;


    [SerializeField] private SharedDamageSlider damageBar;

    private int matchScorePlayer; //For opened add a true
    private int seriesScorePlayer;

    private int matchScoreOpponent; //For opened add a true
    private int seriesScoreOpponent;

    // _spawnedCardUIObjects is not currently used, but keeping it if there's a future use.
    private readonly List<GameObject> _spawnedCardUIObjects = new List<GameObject>();
    // _cardUIMap is not currently used, but keeping it if there's a future use (e.g., mapping card data to UI objects).
    private Dictionary<FixedString64Bytes, CardUIObject> _cardUIMap =
        new Dictionary<FixedString64Bytes, CardUIObject>();


    [Header("Card Drawing Settings")]
    [Tooltip("The delay in seconds between drawing each card.")]
    [SerializeField] private float cardDrawDelay = 0.3f;

    [Header("Card UI Visuals")]
    [Tooltip("The uniform scale applied to each CardUIObject in the hand.")]
    [SerializeField] private float cardUIScale = 0.3f;
    [Tooltip("Amount to offset Z-position of cards to prevent overlap visually. " +
             "A positive value makes higher index cards appear closer to the camera.")]
    [SerializeField] private float zOffsetPerCard = 0.5f;

    [Header("Drag & Drop Settings")]
    [Tooltip("All possible drop points for cards in the lanes.")]
    [SerializeField] private List<Transform> cardDropPoints = new List<Transform>();
    [Tooltip("All possible drop points for opponent cards in the lanes.")]
    [SerializeField] private List<Transform> cardDropPointsOpponent = new List<Transform>();
    [Tooltip("The radius within which a card will snap to the nearest drop point.")]

    [SerializeField] private InfoPanelPlayerUI infoUI; //Prefab component
    [SerializeField] private InfoPanelPlayerUI opponentUI; //Prefab component
    [SerializeField] private float snapHitRadius = 2.0f;
    [Tooltip("The time it takes for the card to snap to the target position.")]
    [SerializeField] private float snapDuration = 0.15f;

    [SerializeField] private Image playerScoreImg;
    [SerializeField] private Image opponentScoreImg;
    [SerializeField] private Image playerSerieScoreImg;
    [SerializeField] private Image opponentSerieScoreImg;

    private CardUIObject currentDraggedCard = null;
    private Vector3 originalCardPosition;

    private List<GameObject> handCards = new();

    public List<GameObject> boardCardsPlayer = new();

    private List<GameObject> deadCards = new();

    public List<GameObject> boardCardsOpponent = new();

    private PlayerState localPS;
    private PlayerState otherPS;

    public List<Transform> CardDropPoints => cardDropPoints;
    public List<Transform> CardDropPointsOpponent => cardDropPointsOpponent;
    public PlayerState LocalPS => localPS;
    public float CardUIScale => cardUIScale;
    public GameObject CardUIObjectPrefab => cardUIObjectPrefab;
    public Transform SpawnPoint => spawnPoint;

    public SharedDamageSlider DamageBar => damageBar;

    public int MatchScorePlayer => matchScorePlayer;
    public int SeriesScorePlayer => seriesScorePlayer;

    public int MatchScoreOpponent => matchScoreOpponent;
    public int SeriesScoreOpponent=> seriesScoreOpponent;

    public Transform LocalPlayerHitPoint
    {
        get { return localPlayerHitPoint; }
    }
    public Transform OpponentPlayerHitPoint
    {
        get { return opponentPlayerHitPoint; }
    }
    public PlayerState OtherPS
    {
        get => otherPS;
        set => otherPS = value;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("BalleUIObject: Multiple instances found, destroying duplicate.");
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
    }

    private void Start()
    {
        Debug.Log("BalleUIObject: Start method called.");
        if (!getPlayers())
        {
            Debug.LogWarning("BalleUIObject: Failed to fetch local Players. Will attempt again if needed.");
        }

        StartDrawingCards();
        SetSeriesScoreUI(0, SeriesScorePlayer);
        SetSeriesScoreUI(1, SeriesScoreOpponent);

    }

    private void Update()
    {
        if (localPS != null)
        {   
            var clientId = PlayerManager.Instance.LocalHumanPlayer.PlayerState.clientID.Value;
            var opponentId = clientId + 1;
            // string title,
            // int    matchScore,
            // int    seriesScore,
            // string className,
            // int    deckCount,
            // int    drawnNext

            matchScorePlayer = GameBoard.Instance.GetMatchScoreForClient(clientId); //For opened add a true
            seriesScorePlayer = GameBoard.Instance.GetSeriesScoreForClient(clientId);


            var className = GameBoard.Instance.GetPlayerClassForClient(clientId);
            var deckCount = GameBoard.Instance.GetDeckCountForClient(clientId);
            var drawnNext = GameBoard.Instance.GetCardsDrawnNextForClient(clientId);
            var graveCount = GameBoard.Instance.GetGraveCoutForClient(clientId);
            infoUI.SetData(graveCount, className.ToString(), deckCount, drawnNext);

            matchScoreOpponent = GameBoard.Instance.GetMatchScoreForClient(opponentId); //For opened add a true
            seriesScoreOpponent = GameBoard.Instance.GetSeriesScoreForClient(opponentId);

            var classNameOpponent = GameBoard.Instance.GetPlayerClassForClient(opponentId);
            var deckCountOpponent = GameBoard.Instance.GetDeckCountForClient(opponentId);
            var drawnNextOpponent = GameBoard.Instance.GetCardsDrawnNextForClient(opponentId);
            var graveCountOpponent = GameBoard.Instance.GetGraveCoutForClient(clientId);
            opponentUI.SetData( graveCountOpponent, classNameOpponent.ToString(), deckCountOpponent, drawnNextOpponent);
        }
    }

    public void SetMatchScoreUI(int playerID, int score)
    {
        if (playerID == 0)
        {
            switch (score)
            {
                case 1:
                    playerScoreImg.sprite = Resources.Load<Sprite>("Series_1_Point");
                    break;
                case 2:
                    playerScoreImg.sprite = Resources.Load<Sprite>("Series_2_Point");
                    break;
                case 3:
                    playerScoreImg.sprite = Resources.Load<Sprite>("Series_3_Point");
                    break;
                default:
                    playerScoreImg.sprite = Resources.Load<Sprite>("Series_0_Point");
                    break;

            }
        }
        else
        {
            switch (score)
            {
                case 1:
                    opponentScoreImg.sprite = Resources.Load<Sprite>("Series_1_Point");
                    break;
                case 2:
                    opponentScoreImg.sprite = Resources.Load<Sprite>("Series_2_Point");
                    break;
                case 3:
                    opponentScoreImg.sprite = Resources.Load<Sprite>("Series_3_Point");
                    break;
                default:
                    opponentScoreImg.sprite = Resources.Load<Sprite>("Series_0_Point");
                    break;
            }
        }
   
    }

    public void SetSeriesScoreUI(int playerID, int score)
    {
        if (playerID == 0)
        {
            switch (score)
            {
                case 1:
                    playerSerieScoreImg.sprite = Resources.Load<Sprite>("series_1");
                    break;
                case 2:
                    playerSerieScoreImg.sprite = Resources.Load<Sprite>("series_2");
                    break;
                case 3:
                    playerSerieScoreImg.sprite = Resources.Load<Sprite>("series_3");
                    break;
                default:
                    playerSerieScoreImg.sprite = Resources.Load<Sprite>("series_0");
                    break;

            }
        }
        else
        {
            switch (score)
            {
                case 1:
                    opponentSerieScoreImg.sprite = Resources.Load<Sprite>("series_1");
                    break;
                case 2:
                    opponentSerieScoreImg.sprite = Resources.Load<Sprite>("series_2");
                    break;
                case 3:
                    opponentSerieScoreImg.sprite = Resources.Load<Sprite>("series_3");
                    break;
                default:
                    opponentSerieScoreImg.sprite = Resources.Load<Sprite>("series_0");
                    break;
            }
        }
   
    }

    private void OnEnable()
    {
        MovesSubmittedButton.OnMovesSubmitted += HandleSeeResults;
        NextRoundButton.OnNextRound += HandleNextRound;
    }

    private void OnDisable()
    {
        MovesSubmittedButton.OnMovesSubmitted -= HandleSeeResults;
        NextRoundButton.OnNextRound -= HandleNextRound;
    }


    private void HandleSeeResults()
    {
        if (ActionReplayManager.Instance != null)
        {
            StartCoroutine(HandleSeeResultsRoutine());
        }
        else
        {
            Debug.LogError("ActionReplayManager is not initialized!");
        }
    }
    
    public void DisplayOpponentBoard(OpponentSnapshot snapshot)
    {
        var board = snapshot.board;

        for (int laneIndex = 0; laneIndex < 3; laneIndex++)
        {
            LaneBattleState lane = laneIndex switch
            {
                0 => board.lane0,
                1 => board.lane1,
                2 => board.lane2,
                _ => null
            };

            if (lane == null) continue;

            TrySpawnCardFromSnapshot(lane.zone1, laneIndex, 0);
            TrySpawnCardFromSnapshot(lane.zone2, laneIndex, 1);
        }
    }


    public void SetGivenDamage(int playerGivenDamageValue = 0, int opponentGivenDamageValue = 0)
    {
        playerGivenDamage.text = playerGivenDamageValue.ToString();
        opponentGivenDamage.text = opponentGivenDamageValue.ToString();
    }

    public void AnimateDamageChange(
    int playerID,   // 0 = local player, 1 = opponent
    int amount,     // negative for damage, positive for heal
    GameObject floatingTextPrefab,
    Camera uiCamera,
    Canvas mainCanvas)
    {
        
        damageBar.UpdateDamage(playerID, amount);

        int playerGivenDamageValue = (int)damageBar.playerDamage;
        int opponentGivenDamageValue = (int)damageBar.totalDamage - (int)damageBar.playerDamage;

        SetGivenDamage(playerGivenDamageValue, opponentGivenDamageValue);
        

        Transform hitPoint = playerID == 0 ? localPlayerHitPoint : opponentPlayerHitPoint;

        Vector3 screenPos = uiCamera.WorldToScreenPoint(hitPoint.position);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            mainCanvas.transform as RectTransform,
            screenPos,
            uiCamera,
            out Vector2 localPoint
        );

        GameObject floatingText = Instantiate(floatingTextPrefab, mainCanvas.transform);
        RectTransform rect = floatingText.GetComponent<RectTransform>();
        rect.anchoredPosition = localPoint;

        TMP_Text tmp = floatingText.GetComponent<TMP_Text>();
        tmp.text = amount.ToString();
        tmp.color = amount < 0 ? Color.red : Color.green;

        StartCoroutine(FloatAndFadeText(rect, tmp));

        // Optional shake
        StartCoroutine(ShakeUIElement(damageBar.transform));
    }

    private IEnumerator FloatAndFadeText(RectTransform rect, TMP_Text tmp)
    {
        Vector2 start = rect.anchoredPosition;
        Vector2 end = start + new Vector2(0f, 50f); // float up
        float duration = 0.8f;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float p = t / duration;
            rect.anchoredPosition = Vector2.Lerp(start, end, p);
            tmp.alpha = Mathf.Lerp(1f, 0f, p);
            yield return null;
        }

        Destroy(rect.gameObject);
    }
    public IEnumerator ShakeUIElement(Transform uiTransform, float range=4)
    {
        Vector3 originalPos = uiTransform.localPosition;

        float duration = 0.5f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float x = Random.Range(-range, range);
            float y = Random.Range(-range, range);
            uiTransform.localPosition = originalPos + new Vector3(x, y, 0f);
            yield return null;
        }

        uiTransform.localPosition = originalPos;
    }

    public Transform GetPlayerHitPoint(int playerID)
    {
        if (playerID == 0)
            return localPlayerHitPoint;
        else if (playerID == 1)
            return opponentPlayerHitPoint;
        else
        {
            Debug.LogWarning($"Invalid playerID: {playerID}");
            return null;
        }
    }

    private void TrySpawnCardFromSnapshot(BattleCardInstance instance, int laneIndex, int zoneIndex)
    {
        if (instance == null || instance.cardData == null)
            return;

        int index = GetZoneIndex(laneIndex, zoneIndex);

        if (index < 0 || index >= cardDropPointsOpponent.Count)
        {
            Debug.LogWarning($"Invalid drop point index: {index}");
            return;
        }

        Transform spawnPoint = cardDropPointsOpponent[index];

        GameObject newOpponentCardGO = Instantiate(cardUIObjectPrefab, spawnPoint.position, spawnPoint.rotation);
        newOpponentCardGO.transform.localScale = Vector3.one * cardUIScale;
        CardUIObject cardUI = newOpponentCardGO.GetComponent<CardUIObject>();
        cardUI.SetCardData(instance.cardData);
        //cardUI.ApplyScale(cardUIScale);

        boardCardsOpponent.Add(newOpponentCardGO);
    }

    public int GetZoneIndex(int laneIndex, int zoneIndex)
    {
        return laneIndex * 2 + zoneIndex;
    }

    private IEnumerator HandleSeeResultsRoutine()
    {
        // 1. Wait for all action animations to complete
        yield return StartCoroutine(PlayActionAnimations());

        // 2. Then clear dead cards
        ClearBoardOfDeadCards();
        ClearOpponentCards();
    }


    private void HandleNextRound()
    {
        //Refresh the hand
        
        StartDrawingCards();
    }

    private IEnumerator PlayActionAnimations()
    {
        yield return StartCoroutine(ActionReplayManager.Instance.PlayActionLog());

        // Optionally: enable the "Next Round" button here, or notify something else
        Debug.Log("Action animations complete.");
    }

    private void ClearOpponentCards()
    {
        var cardsToRemove = new List<GameObject>();
        foreach (GameObject cardGO in boardCardsOpponent)
        {
            cardsToRemove.Add(cardGO);
        }

        foreach (GameObject deadGO in cardsToRemove)
        {
            boardCardsOpponent.Remove(deadGO);
            
            deadGO.transform.SetParent(deathPoint, worldPositionStays: true);

            deadGO.transform
                .DOMove(deathPoint.position, 0.5f)
                .OnComplete(() =>
                {
                    // Optional: once it arrives, you could disable or destroy it
                    deadGO.SetActive(false);
                    // OR Destroy(deadGO);
                })
                .SetEase(Ease.InQuad);
        }
    }

    private void ClearBoardOfDeadCards()
    {

        var cardsToRemove = new List<GameObject>();
        
        foreach (GameObject cardGO in boardCardsPlayer)
        {
            cardsToRemove.Add(cardGO);
        }

        Debug.Log("Cards in the board: " + boardCardsPlayer.Count);
        
        foreach (GameObject deadGO in cardsToRemove)
        {
            boardCardsPlayer.Remove(deadGO);
            deadCards.Add(deadGO);

            deadGO.transform.SetParent(deathPoint, worldPositionStays: true);

            deadGO.transform
                .DOMove(deathPoint.position, 0.5f)
                .OnComplete(() =>
                {
                    // Optional: once it arrives, you could disable or destroy it
                    deadGO.SetActive(false);
                    // OR Destroy(deadGO);
                })
                .SetEase(Ease.InQuad);
        }
    }

    private void StartDrawingCards()
    {
        Debug.Log("BalleUIObject: Starting card drawing sequence.");
        if (localPS == null || cardUIObjectPrefab == null || splineContainer == null)
        {
            Debug.LogError("BalleUIObject: Missing references for drawing cards. Make sure PlayerState is ready and prefabs/spline are assigned.");
            return;
        }

        ClearHandUI();

        DG.Tweening.Sequence drawSequence = DOTween.Sequence();

        foreach (var cardData in localPS.hand)
        {
            drawSequence.AppendCallback(() =>
            {
                DrawSingleCard(cardData);
            });
            drawSequence.AppendInterval(cardDrawDelay);
        }
        drawSequence.OnComplete(() => Debug.Log("BalleUIObject: Card drawing sequence completed."));
    }

    private void DrawSingleCard(CardData cardData)
    {
        if (handCards.Count >= maxHandSize)
        {
            Debug.LogWarning($"BalleUIObject: Max hand size ({maxHandSize}) reached. Cannot draw more cards.");
            return;
        }

        GameObject newCardGO = Instantiate(cardUIObjectPrefab, spawnPoint.position, spawnPoint.rotation, handContainer);
        CardUIObject cardUI = newCardGO.GetComponent<CardUIObject>();

        if (cardUI != null)
        {
            cardUI.SetCardData(cardData);
            cardUI.ApplyScale(cardUIScale);
            newCardGO.transform.localScale = Vector3.one * cardUIScale;
            handCards.Add(newCardGO); // Add to handCards when drawn
            UpdateCardPosition();
        }
        else
        {
            Destroy(newCardGO);
        }
    }

    private void ClearHandUI()
    {
        foreach (GameObject cardGO in handCards)
        {
            // It's safer to check if the GameObject still exists before destroying,
            // especially if some cards might have been removed already by other game logic.
            if (cardGO != null) 
            {
                Destroy(cardGO);
            }
        }
        handCards.Clear();
        _cardUIMap.Clear(); // Clear _cardUIMap as well
    }

    private void UpdateCardPosition()
    {
        if (handCards.Count == 0) return;

        float cardSpacing = 1f / (maxHandSize + 1);
        float totalWidth = cardSpacing * (handCards.Count - 1);
        float startPosition = 0.5f - (totalWidth / 2f);

        Spline spline = splineContainer.Spline;

        for (int i = 0; i < handCards.Count; i++)
        {
            float p = startPosition + i * cardSpacing;
            Vector3 splinePosition = spline.EvaluatePosition(p);
            Vector3 forward = spline.EvaluateTangent(p);
            Vector3 up = spline.EvaluateUpVector(p);
            Quaternion rotation = Quaternion.LookRotation(up, Vector3.Cross(up, forward).normalized);

            splinePosition.z += i * zOffsetPerCard;

            handCards[i].transform.DOMove(splinePosition, 0.25f).SetEase(Ease.OutQuad);
            handCards[i].transform.DOLocalRotateQuaternion(rotation, 0.25f).SetEase(Ease.OutQuad);
            handCards[i].transform.localScale = Vector3.one * cardUIScale;
        }
    }

    private bool getPlayers()
    {
        localPS = PlayerManager.Instance.LocalHumanPlayer.PlayerState;

        if (localPS == null)
        {
            return false;
        }

        PlayerState[] allStates = Object.FindObjectsByType<PlayerState>(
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

    // --- DRAG & DROP METHODS ---

    public void OnCardDragStart(CardUIObject card)
    {
        currentDraggedCard = card;
        originalCardPosition = card.transform.position;
    }

    public void OnCardDragging(CardUIObject card, Vector3 newPosition)
    {
        //Maybe do Funcky stuff
    }


    public void OnCardDragEnd(CardUIObject card)
    {
        if (currentDraggedCard != card)
        {
            Debug.LogWarning($"BalleUIObject: OnCardDragEnd received for a card ({card.name}) not currently marked as dragged. Ignoring.");
            return;
        }

        Transform closestDropPointTransform = GetClosestDropPointInRadius(card.transform.position);

        if (closestDropPointTransform != null)
        {
            LaneDropZone dropZone = closestDropPointTransform.GetComponent<LaneDropZone>();
            if (dropZone == null)
            {
                Debug.LogError($"BalleUIObject: Drop point {closestDropPointTransform.name} is missing a LaneDropZone component! Returning card to hand.");
                card.transform.DOMove(originalCardPosition, snapDuration).OnComplete(() => UpdateCardPosition()).SetEase(Ease.OutQuad);
                currentDraggedCard = null;
                return;
            }

            int targetZoneIndex = dropZone.zoneIndex;
            FixedString64Bytes cardIdToPlay = card.instanceID; 

            
            card.transform.DOMove(closestDropPointTransform.position, snapDuration)
                .OnComplete(() => {
                    
                    // Remove the UI card from the handCards list
                    if (handCards.Contains(card.gameObject))
                    {
                        boardCardsPlayer.Add(card.gameObject);
                        handCards.Remove(card.gameObject);
                        Debug.Log($"BalleUIObject: Removed {card.name} from handCards list. Current hand size: {handCards.Count}");
                        UpdateCardPosition(); // Re-arrange the remaining cards visually
                    }
                    else
                    {
                        Debug.LogWarning($"BalleUIObject: Card {card.name} snapped but was not found in handCards. This shouldn't happen if logic is correct.");
                    }

                    card.transform.SetParent(closestDropPointTransform);
                    card.transform.localPosition = Vector3.zero; // Adjust if needed
                    card.transform.localRotation = Quaternion.identity; // Adjust if needed (e.g., Quaternion.Euler(0, 0, 0))

                    if (PlayerManager.Instance.LocalHumanPlayer != null)
                    {
                        PlayerManager.Instance.makeMoveFromUI(targetZoneIndex, cardIdToPlay); 
                    }
                    else
                    {
                        Debug.LogError("BalleUIObject: LocalHumanPlayer not found in PlayerManager. Cannot send move to backend.");
                    }

                })
                .SetEase(Ease.OutQuad);
        }
        else
        {
            card.transform.DOMove(originalCardPosition, snapDuration)
                .OnComplete(() => {
                    UpdateCardPosition(); 
                })
                .SetEase(Ease.OutQuad);
        }
        currentDraggedCard = null;
    }

    private Transform GetClosestDropPointInRadius(Vector3 currentCardPosition)
    {
        Transform closest = null;
        float minDistanceSq = snapHitRadius * snapHitRadius;

        if (cardDropPoints == null || cardDropPoints.Count == 0)
        {
            Debug.LogWarning("BalleUIObject: cardDropPoints list is empty or null. No snapping can occur.");
            return null;
        }

        foreach (Transform dropPoint in cardDropPoints)
        {
            if (dropPoint == null)
            {
                Debug.LogWarning("BalleUIObject: A null reference found in cardDropPoints list. Please check assignments in Inspector.");
                continue;
            }

            float distSq = (dropPoint.position - currentCardPosition).sqrMagnitude;
            // Debug.Log($"BalleUIObject: Checking drop point {dropPoint.name} at {dropPoint.position}. Distance squared: {distSq}. Min distance sq: {minDistanceSq}"); // Too verbose for continuous play

            if (distSq < minDistanceSq)
            {
                minDistanceSq = distSq;
                closest = dropPoint;
            }
        }

        return closest;
    }

    private void OnDrawGizmos()
    {
        if (cardDropPoints == null) return;

        Gizmos.color = Color.yellow;

        foreach (Transform dropPoint in cardDropPoints)
        {
            if (dropPoint != null)
            {
                Gizmos.DrawWireSphere(dropPoint.position, snapHitRadius);

                Gizmos.color = Color.cyan;
                Gizmos.DrawSphere(dropPoint.position, 0.1f);
                Gizmos.color = Color.yellow;
            }
        }

        foreach (Transform dropPointOpponent in cardDropPointsOpponent)
        {
            if (dropPointOpponent != null)
            {
                Gizmos.DrawWireSphere(dropPointOpponent.position, snapHitRadius);

                Gizmos.color = Color.cyan;
                Gizmos.DrawSphere(dropPointOpponent.position, 0.1f);
                Gizmos.color = Color.yellow;
            }
        }
    }
}