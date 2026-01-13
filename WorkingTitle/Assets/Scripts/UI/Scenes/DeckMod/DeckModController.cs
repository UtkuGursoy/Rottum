using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Text;

public class DeckModificationController : MonoBehaviour
{
    public static DeckModificationController instance;

    [Header("Spawn Settings")]

    [Header("Selection Settings")]
    [SerializeField] private int _selectableCount = 3;

    [Header("UI References")]
    [SerializeField] private TMP_Text _headerText;
    [SerializeField] private GameObject BeforeEffectContainer;
    [SerializeField] private GameObject AfterEffectContainer;
    [SerializeField] private EffectButton[] EffectButtons = new EffectButton[4];

    [Header("Card Prefab + Layout")]
    [SerializeField] private GameObject _cardPrefab;
    [SerializeField] private Transform _cardParent;
    [SerializeField] private GridLayoutGroup _layoutGroup;

    [Header("Visuals")]
    [SerializeField] private float _scrollCardsScale = 1.6f;
    [SerializeField] private bool _testing = false;

    private List<GameObject> Cards = new List<GameObject>();
    private List<GameObject> SelectedCards = new List<GameObject>();
    private DeckEffect _chosenEffect;
    private PlayerState localPS, otherPS;

    private void Awake()
    {
        if (instance == null) instance = this;

        // start on the “before” screen
        BeforeEffectContainer.SetActive(true);
        AfterEffectContainer.SetActive(false);

        if (!GetPlayers()) return;

        Debug.Log("_testing = " + _testing);

        // pick your four effects
        var effects = _testing
            ? new List<DeckEffect> {
                new BoostMonstersEffect(3,1,1),
                new GiveTagsEffect(5,MonsterCard.Tag.Cleave),
                new BoostSelectedMonstersEffect(5,2,2),
                new GiveSelectedTagsEffect(3,MonsterCard.Tag.Deathburst)
            }
            : DeckEffectManager.Instance.GetOneOfEachEffectType();

        // wire up each panel
        for (int i = 0; i < EffectButtons.Length; i++)
        {
            var e = effects[i];
            EffectButtons[i].Configure(e, () => OnEffectClicked(e));
        }
    }

    private bool GetPlayers()
    {
        localPS = PlayerManager.Instance.LocalHumanPlayer.PlayerState;
        if (localPS == null) return false;

        var allStates = UnityEngine.Object.FindObjectsByType<PlayerState>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );
        foreach (var ps in allStates)
            if (ps != localPS)
            {
                otherPS = ps;
                break;
            }

        return otherPS != null;
    }

    private void OnEffectClicked(DeckEffect effect)
    {
        _chosenEffect = effect;
        _selectableCount = effect.TargetSelectionAmount;
        ToggleEffectUI(showBefore: false);

        SpawnCards();


        if (effect.RequiresTargetSelection)
            UpdateHeader($"Select {_selectableCount} cards (0/{_selectableCount})");
        else
            AutoSelectRandomCards();
    }

    private void ToggleEffectUI(bool showBefore)
    {
        BeforeEffectContainer.SetActive(showBefore);
        AfterEffectContainer.SetActive(!showBefore);
    }

    public void SpawnCards()
    {

        // tear down old
        foreach (var go in Cards) Destroy(go);
        Cards.Clear();
        SelectedCards.Clear();

        // collect up to NumOfCardsToSpawn monster cards
        var monsters = new List<CardData>();
        int count = 0;
        foreach (var cd in localPS.deck)
        {
            Debug.Log(cd);
            if (cd.cardType == CardBase.CardType.Monster)
            {
                monsters.Add(cd);
                count++;
            }
        }

        if (monsters.Count == 0)
        {
            Debug.LogWarning("No monsters in deck to display.");
            return;
        }

        // instantiate them
        foreach (var cd in monsters)
        {
            var go = Instantiate(_cardPrefab, _cardParent);
            Cards.Add(go);

            var ui = go.GetComponent<CardUIDeckMod>();
            ui.ApplyScale(_scrollCardsScale);
            ui.SetCardData(cd);

            // ensure we can click
            var img = go.GetComponent<Image>();
            if (img != null) img.raycastTarget = true;
        }

        _layoutGroup?.SetLayoutHorizontal();
        _layoutGroup?.SetLayoutVertical();
    }

    private void AutoSelectRandomCards()
    {
        int n = Mathf.Min(_selectableCount, Cards.Count);
        var chosen = Cards
            .OrderBy(_ => Random.value)
            .Take(n)
            .ToList();

        // clear any prior
        SelectedCards = chosen;

        // for each, mark selected *and* preview the effect
        foreach (var go in chosen)
        {
            var mod = go.GetComponent<CardUIDeckMod>();
            mod.SetSelected(true);
            mod.ApplyEffectVisual(_chosenEffect);
        }

        UpdateHeader($"Automatically modified {n} cards");
    }


    public void OnCardClicked(GameObject cardGO)
    {
        var mod = cardGO.GetComponent<CardUIDeckMod>();

        // If already selected → deselect & unapply
        if (SelectedCards.Remove(cardGO))
        {
            mod.SetSelected(false);
            mod.UnapplyEffectVisual();
        }
        else
        {
            // If we're at capacity, pop the oldest off → deselect & unapply
            if (SelectedCards.Count >= _selectableCount)
            {
                var oldGO = SelectedCards[0];
                SelectedCards.RemoveAt(0);

                var oldMod = oldGO.GetComponent<CardUIDeckMod>();
                oldMod.SetSelected(false);
                oldMod.UnapplyEffectVisual();
            }

            // Now select & apply
            SelectedCards.Add(cardGO);
            mod.SetSelected(true);
            mod.ApplyEffectVisual(_chosenEffect);
        }

        // Update header
        UpdateHeader($"Select {_selectableCount} cards ({SelectedCards.Count}/{_selectableCount})");
    }

    private void UpdateHeader(string text)
    {
        if (_headerText != null)
            _headerText.text = text;
    }

    public void OnApplyButtonClicked()
    {
        if (_chosenEffect == null || SelectedCards.Count != _selectableCount)
        {
            Debug.LogWarning($"Must pick exactly {_selectableCount} cards before applying.");
            return;
        }

        var idStrings = SelectedCards
            .Select(go => go.GetComponent<CardUIDeckMod>().instanceID.ToString())
            .ToList();

        // submit via the List<string> overload:
        localPS.SubmitDeckModification(_chosenEffect.EffectID, idStrings);
        AudioManager.Instance.PlayClickSound();

        Debug.LogWarning("PRINTBELOW");
        DeckUtils.PrintDeck(localPS.deck);
        
    }
}
