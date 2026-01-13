using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UIElements;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor.PackageManager;
#endif


public class ActionReplayManager : MonoBehaviour
{

    public event Action OnReplayFinished;

    public Camera uiCamera; // Assign this in the Inspector
    public Canvas mainCanvas; // your Screen Space - Camera canvas
    public float animationDelay = 0.0f;
    [SerializeField] public TMP_Text notificationText;
    [SerializeField] private GameObject directAttackMessagePrefab; // assign in Inspector
    public static ActionReplayManager Instance { get; private set; }

    [SerializeField] private GameObject floatingTextPrefab; // Assign this in Inspector

    [SerializeField] private GameObject puffOfSmokePrefab;
    [SerializeField] private GameObject arrowPrefab; // assign AttackArrow prefab in Inspector

    [SerializeField] private GameObject cardUIObjectPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float cardUIScale;

    [SerializeField] private UnityEngine.UI.Button NextRoundButon;

    public void SetTractable()
    {
        NextRoundButon.interactable = true;

        Color color = new Color(1f, 1f, 1f);
        color.a = Mathf.Clamp01(1f); // Clamp to 0–1 range
        NextRoundButon.image.color = color;
    }

    public void SetIntractable()
    {
        NextRoundButon.interactable = false;

        Color color = new Color(0f, 1f, 1f);
        color.a = Mathf.Clamp01(0.7f); // Clamp to 0–1 range
        NextRoundButon.image.color = color;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }


    public IEnumerator PlayActionLog()
    {
        var actionLog = GameBoard.Instance.actionLog;

        foreach (var entry in actionLog)
        {
            yield return StartCoroutine(AnimateEntry(entry));
        }

        SetTractable();
        BalleUIObject.Instance.SetMatchScoreUI(0, BalleUIObject.Instance.MatchScorePlayer);
        BalleUIObject.Instance.SetMatchScoreUI(1, BalleUIObject.Instance.MatchScoreOpponent);
        OnReplayFinished?.Invoke(); // notify when done
    }

    private IEnumerator AnimateEntry(ActionLogEntry entry)
    {
        switch (entry.actionType)
        {
            case ActionType.BuffApplied:
                yield return AnimateBuffApplied(entry);
                break;
            case ActionType.ShieldApplied:
                yield return AnimateShieldApplied(entry);
                break;
            case ActionType.SpellFizzled:
                yield return AnimateSpellFizzled(entry);
                break;
            case ActionType.SpellDamagedMonster:
                yield return AnimateSpellDamagedMonster(entry);
                break;
            case ActionType.Death:
                yield return AnimateDeath(entry);
                break;
            case ActionType.SpellToGrave:
                yield return AnimateSpellToGrave(entry);
                break;
            case ActionType.SpellDamagesPlayer:
                yield return AnimateSpellDamagesPlayer(entry);
                break;
            case ActionType.MonsterAttackedMonsterResult:
                yield return AnimateMonsterAttackedMonster(entry);
                break;
            case ActionType.MonsterAttackedDirectDamage:
                yield return AnimateMonsterAttackedDirect(entry);
                break;
            case ActionType.ShieldChargeUsed:
                yield return AnimateShieldChargeUsed(entry);
                break;
            case ActionType.ShieldDepleted:
                yield return AnimateShieldDepleted(entry);
                break;
            case ActionType.DrawsModified:
                yield return AnimateDrawsModified(entry);
                break;
            case ActionType.AmbushDestroyedMonster:
                yield return AnimateAmbushDestroyedMonster(entry);
                break;
            case ActionType.DamageEvaded:
                yield return AnimateDamageEvaded(entry);
                break;
            case ActionType.OverkillDamage:
                yield return AnimateOverkillDamage(entry);
                break;
            case ActionType.CleaveDamage:
                yield return AnimateCleaveDamage(entry);
                break;
            case ActionType.MonsterEnraged:
                yield return AnimateMonsterEnraged(entry);
                break;
            case ActionType.SanctuaryBuffApplied:
                yield return AnimateSanctuaryBuff(entry);
                break;
            case ActionType.SpellsBuffed:
                yield return AnimateSpellsBuffed(entry);
                break;
            case ActionType.AssassinDestroyedMonster:
                yield return AnimateAssassinDestroyedMonster(entry);
                break;
            case ActionType.HarbingerDamagesOpponent:
                yield return AnimateHarbingerDamagesOpponent(entry);
                break;
            case ActionType.SpellDestroyed:
                yield return AnimateSpellDestroyed(entry);
                break;
            case ActionType.DamageReduced:
                yield return AnimateDamageReduced(entry);
                break;
            case ActionType.AttackDirectDeclared:
                yield return AnimateAttackDirectDeclared(entry);
                break;
            case ActionType.AttackMonsterDeclared:
                yield return AnimateAttackMonsterDeclared(entry);
                break;
            case ActionType.NerfApplied:
                yield return AnimateNerfApplied(entry);
                break;
            case ActionType.PlayerHealed:
                yield return AnimatePlayerHealed(entry);
                break;
            case ActionType.ThornsDamage:
                yield return AnimateThornsDamage(entry);
                break;
            case ActionType.DeathburstDamage:
                yield return AnimateDeathburst(entry);
                break;
            case ActionType.MonsterSummoned:
                yield return AnimateMonsterSummoned(entry);
                break;
            case ActionType.TokenSummoned:
                yield return AnimateTokenSummoned(entry);
                break;
            case ActionType.AttackModified:
                yield return AnimateAttackModified(entry);
                break;
            case ActionType.MonsterHealthIncrease:
                yield return AnimateMonsterHealthIncrease(entry);
                break;

            default:
                Debug.LogWarning($"Unhandled ActionType: {entry.actionType}");
                break;
        }
    }



    private IEnumerator AnimateDrawsModified(ActionLogEntry entry)
    {
        AudioManager.Instance.PlaySFX(SFXType.DrawsModified);
        Debug.Log("[Replay] DrawsModified animation started.");

        if (notificationText == null)
        {
            Debug.LogWarning("DrawsModified: No notification text assigned.");
            yield break;
        }

        int value = entry.value;
        if (value == 0)
            yield break;

        string playerName = entry.sourcePlayerID.ToString(); // implement this if needed

        string drawChange = value > 0
            ? $"{playerName} will draw {value} more card{(value == 1 ? "" : "s")} next turn."
            : $"{playerName} will draw {Mathf.Abs(value)} fewer card{(Mathf.Abs(value) == 1 ? "" : "s")} next turn.";

        notificationText.text = drawChange;
        notificationText.alpha = 1f;

        float duration = 2f;
        float fadeTime = 1f;
        yield return new WaitForSeconds(duration);

        float t = 0f;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            notificationText.alpha = Mathf.Lerp(1f, 0f, t / fadeTime);
            yield return null;
        }

        notificationText.text = "";
    }


    private IEnumerator AnimateAttackModified(ActionLogEntry entry)
    {
        Debug.Log("[Replay] AttackModified animation triggered.");

        var card = UnityEngine.Object.FindObjectsByType<CardUIBattle>(FindObjectsSortMode.None)
            .FirstOrDefault(c => c.instanceID.ToString() == entry.targetCardID.ToString());

        if (card == null)
        {
            Debug.LogWarning("AttackModified: No matching CardUIBattle found.");
            yield break;
        }

        int atkBuff = entry.value;

        if (atkBuff == 0)
        {
            Debug.LogWarning("AttackModified had a value of 0 — no animation will play.");
            yield break;
        }

        // Use your unified stat animation method
        card.AnimateStatBuff(
            buffAmount: atkBuff,
            statText: card.AttackText,
            worldOffset: Vector3.up * 1.5f,
            screenOffset: new Vector2(30f, 0f), // adjust for attack side
            color: Color.yellow,
            floatingTextPrefab,
            uiCamera,
            mainCanvas
        );

        yield return WaitBrief();
    }

    private IEnumerator AnimateMonsterHealthIncrease(ActionLogEntry entry)
    {
        AudioManager.Instance.PlaySFX(SFXType.Buff);
        Debug.Log("[Replay] Monster health increased.");

        var card = UnityEngine.Object.FindObjectsByType<CardUIBattle>(FindObjectsSortMode.None)
            .FirstOrDefault(c => c.instanceID.ToString() == entry.targetCardID.ToString());

        if (card == null)
        {
            Debug.LogWarning("MonsterHealthIncrease: No matching CardUIBattle found.");
            yield break;
        }

        int hpIncrease = entry.value;

        if (hpIncrease <= 0)
        {
            Debug.LogWarning("MonsterHealthIncrease was called, but HP did not increase.");
            yield break;
        }

        // Reuse the stat animation method from earlier
        card.AnimateStatBuff(
            buffAmount: hpIncrease,
            statText: card.HealthText, // make sure this is publicly accessible
            worldOffset: Vector3.up * 1.5f,
            screenOffset: new Vector2(80f, 0f), // adjust position to match HP side
            color: Color.green,
            floatingTextPrefab,
            uiCamera,
            mainCanvas
        );

        yield return WaitBrief(); // Wait for animation to play
    }



    private IEnumerator AnimateDeath(ActionLogEntry entry)
    {
        AudioManager.Instance.PlaySFX(SFXType.Death);
        Debug.Log("[Replay] A card died.");

        var card = UnityEngine.Object.FindObjectsByType<CardUIBattle>(FindObjectsSortMode.None)
            .FirstOrDefault(c => c.instanceID.ToString() == entry.sourceCardID.ToString());

        if (card == null)
        {
            Debug.LogWarning("Death: No matching CardUIBattle found.");
            yield break;
        }

        // Optional: play a death particle if attached
        var deathEffect = card.GetComponentInChildren<ParticleSystem>();
        deathEffect?.Play();

        // Animate scale down and fade out
        float duration = 0.5f;
        float t = 0f;

        Vector3 startScale = card.transform.localScale;
        Vector3 endScale = Vector3.zero;

        CanvasGroup canvasGroup = card.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = card.gameObject.AddComponent<CanvasGroup>();

        float startAlpha = canvasGroup.alpha;

        while (t < duration)
        {
            t += Time.deltaTime;
            float progress = t / duration;

            card.transform.localScale = Vector3.Lerp(startScale, endScale, progress);
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, progress);

            yield return null;
        }

        canvasGroup.alpha = 0f;
        card.transform.localScale = endScale;

        // Deactivate the card instead of destroying (optional)
        card.gameObject.SetActive(false);

        yield return WaitBrief(); // small delay after animation
    }

    // Examples below:
    private IEnumerator AnimateBuffApplied(ActionLogEntry entry)
    {
        AudioManager.Instance.PlaySFX(SFXType.Buff);
        Debug.Log("[Replay] A Buff was applied.");
        // Find the correct CardUI in scene (e.g., all active battle cards)
        var card = FindObjectsByType<CardUIBattle>(FindObjectsSortMode.None
            ).FirstOrDefault(c => c.instanceID.ToString() == entry.sourceCardID.ToString());


        if (card == null)
        {
            Debug.LogWarning("BuffApplied: No matching CardUIBattle found.");
            yield break;
        }

        int atkBuff = entry.sourceATKAfter - entry.sourceATKBefore;
        int hpBuff = entry.sourceHPAfter - entry.sourceHPBefore;

        if (atkBuff != 0)
        {
            card.AnimateStatBuff(
                buffAmount: atkBuff,
                statText: card.AttackText, // expose this via a public getter or field
                worldOffset: Vector3.up * 1.5f,
                screenOffset: new Vector2(30f, 0f),
                color: Color.yellow,
                floatingTextPrefab,
                uiCamera,
                mainCanvas
            );
        }

        if (hpBuff != 0)
        {
            card.AnimateStatBuff(
                buffAmount: hpBuff,
                statText: card.HealthText, // expose this too
                worldOffset: Vector3.up * 1.5f,
                screenOffset: new Vector2(120f, 0f),
                color: Color.green,
                floatingTextPrefab,
                uiCamera,
                mainCanvas
            );
        }


        yield return WaitBrief(); // Allow animation time before next step
    }

    private IEnumerator AnimateShieldApplied(ActionLogEntry entry)
    {
        AudioManager.Instance.PlaySFX(SFXType.ShieldApplied);
        Debug.Log("[Replay] A shield was applied.");

        var card = UnityEngine.Object.FindObjectsByType<CardUIBattle>(FindObjectsSortMode.None)
        .FirstOrDefault(c => c.instanceID.ToString() == entry.sourceCardID.ToString());

        if (card == null)
        {
            Debug.LogWarning("No matching card found!");
            yield break;
        }

        int newShieldLevel = entry.value; // Example: 0, 1, or 2

        Debug.Log(newShieldLevel);

        card.SetShieldLevel(newShieldLevel);

        yield return WaitBrief();
    }


    private IEnumerator AnimateSpellFizzled(ActionLogEntry entry)
    {
        AudioManager.Instance.PlaySFX(SFXType.Fizzle);
        Debug.Log("[Replay] Spell fizzled!");

        var card = UnityEngine.Object.FindObjectsByType<CardUIBattle>(FindObjectsSortMode.None)
            .FirstOrDefault(c => c.instanceID.ToString() == entry.sourceCardID.ToString());

        if (card == null)
        {
            Debug.LogWarning("SpellFizzled: No matching CardUIBattle found.");
            yield break;
        }

        // 1️ Get card world position
        Vector3 worldPos = card.transform.position + Vector3.up * 1.2f;

        // 2️ Instantiate puff effect
        GameObject puff = Instantiate(puffOfSmokePrefab, worldPos, Quaternion.identity);

        // Optional: parent it to the card so it follows if needed
        puff.transform.SetParent(card.transform);

        // 3️ Wait for the effect to finish (optional)
        ParticleSystem ps = puff.GetComponent<ParticleSystem>();
        if (ps != null)
        {
            yield return new WaitForSeconds(ps.main.duration);
        }
        else
        {
            yield return new WaitForSeconds(1f); // fallback
        }

        Destroy(puff);
    }


    private IEnumerator AnimateSpellDamagedMonster(ActionLogEntry entry)
    {
        AudioManager.Instance.PlaySFX(SFXType.MonsterDamage);
        Debug.Log("[Replay] SpellDamagedMonster triggered.");

        // Find the spell source card
        var sourceCard = UnityEngine.Object.FindObjectsByType<CardUIBattle>(FindObjectsSortMode.None)
            .FirstOrDefault(c => c.instanceID.ToString() == entry.sourceCardID.ToString());

        // Find the monster target card
        var targetCard = UnityEngine.Object.FindObjectsByType<CardUIBattle>(FindObjectsSortMode.None)
            .FirstOrDefault(c => c.instanceID.ToString() == entry.targetCardID.ToString());

        if (sourceCard == null || targetCard == null)
        {
            Debug.LogWarning("SpellDamagedMonster: Source or target card not found.");
            yield break;
        }

        // Positions
        Vector3 sourcePos = sourceCard.transform.position + Vector3.up * 0.5f;
        Vector3 targetPos = targetCard.transform.position + Vector3.up * 0.5f;

        float desiredZ = 0.2f;
        sourcePos.z = desiredZ;
        targetPos.z = desiredZ;

        // 1️⃣ Create an arrow or line
        GameObject arrowGO = Instantiate(arrowPrefab);
        LineRenderer lr = arrowGO.GetComponent<LineRenderer>();

        lr.SetPosition(0, sourcePos);
        lr.SetPosition(1, sourcePos); // start collapsed

        // 2️⃣ Animate the arrow extending
        float duration = 2f;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            Vector3 currentPos = Vector3.Lerp(sourcePos, targetPos, t / duration);
            lr.SetPosition(1, currentPos);
            yield return null;
        }

        lr.SetPosition(1, targetPos);

        // 3️⃣ Apply damage on target monster
        int damage = entry.targetHPBefore - entry.targetHPAfter;
        if (damage > 0)
        {
            targetCard.AnimateHealthChange(-damage, floatingTextPrefab, uiCamera, mainCanvas);
        }

        // 4️⃣ Clean up arrow
        yield return new WaitForSeconds(0.3f);
        Destroy(arrowGO);

        yield return WaitBrief();
    }



    private IEnumerator AnimateSpellToGrave(ActionLogEntry entry)
    {
        Debug.Log("[Replay] A spell was sent to the graveyard.");
        yield return AnimateDeath(entry);
    }

    private IEnumerator AnimateSpellDamagesPlayer(ActionLogEntry entry)
    {
        AudioManager.Instance.PlaySFX(SFXType.PlayerDamage);
        Debug.Log("[Replay] SpellDamagesPlayer triggered.");

        var sourceCard = UnityEngine.Object.FindObjectsByType<CardUIBattle>(FindObjectsSortMode.None)
            .FirstOrDefault(c => c.instanceID.ToString() == entry.sourceCardID.ToString());

        if (sourceCard == null)
        {
            Debug.LogWarning("SpellDamagesPlayer: Source card not found.");
            yield break;
        }

        Transform playerHitPoint = BalleUIObject.Instance.GetPlayerHitPoint((int)entry.targetPlayerID);
        if (playerHitPoint == null)
        {
            Debug.LogWarning("SpellDamagesPlayer: Player hit point not found.");
            yield break;
        }

        Vector3 sourcePos = sourceCard.transform.position + Vector3.up * 0.5f;
        Vector3 targetPos = playerHitPoint.position;

        // 1️ Create the arrow prefab
        GameObject arrowGO = Instantiate(arrowPrefab);
        LineRenderer lr = arrowGO.GetComponent<LineRenderer>();

        lr.SetPosition(0, sourcePos);
        lr.SetPosition(1, sourcePos); // start collapsed

        // 2️ Animate the arrow extending
        float duration = 3f;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            Vector3 currentPos = Vector3.Lerp(sourcePos, targetPos, t / duration);
            lr.SetPosition(1, currentPos);
            yield return null;
        }

        lr.SetPosition(1, targetPos);

        // 3️ Display damage number above player hit point
        ShowFloatingDamageAtPlayer(entry.value, playerHitPoint.position);

        // 4️ Wait briefly and clean up
        yield return new WaitForSeconds(0.3f);
        Destroy(arrowGO);

        yield return WaitBrief();
    }

    private void ShowFloatingDamageAtPlayer(int damageAmount, Vector3 worldPos)
    {
        Vector3 screenPos = uiCamera.WorldToScreenPoint(worldPos);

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
        tmp.text = $"-{damageAmount}";
        tmp.color = Color.red;

        StartCoroutine(FloatAndFadeText(rect, tmp));
    }

    private IEnumerator FloatAndFadeText(RectTransform rect, TMP_Text tmp)
    {
        Vector2 start = rect.anchoredPosition;
        Vector2 end = start + new Vector2(0, 60f); // Move up 60 UI units

        float duration = 2f;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float p = t / duration;

            rect.anchoredPosition = Vector2.Lerp(start, end, p);
            tmp.alpha = 1f - p;

            yield return null;
        }

        Destroy(rect.gameObject);
    }
    private IEnumerator AnimateMonsterAttackedMonster(ActionLogEntry entry)
    {
        Debug.Log("[Replay] MonsterAttackedMonsterResult triggered.");

        var attacker = UnityEngine.Object.FindObjectsByType<CardUIBattle>(FindObjectsSortMode.None)
            .FirstOrDefault(c => c.instanceID.ToString() == entry.sourceCardID.ToString());

        var defender = UnityEngine.Object.FindObjectsByType<CardUIBattle>(FindObjectsSortMode.None)
            .FirstOrDefault(c => c.instanceID.ToString() == entry.targetCardID.ToString());

        if (attacker == null || defender == null)
        {
            Debug.LogWarning("MonsterAttackedMonsterResult: Cards not found.");
            yield break;
        }

        // Apply damage to defender
        int damageToDefender = entry.targetHPBefore - entry.targetHPAfter;
        if (damageToDefender > 0)
        {
            defender.AnimateHealthChange(-damageToDefender, floatingTextPrefab, uiCamera, mainCanvas);
        }

        int damageToAttacker = entry.sourceHPBefore - entry.sourceHPAfter;
        if (damageToAttacker > 0)
        {
            attacker.AnimateHealthChange(-damageToAttacker, floatingTextPrefab, uiCamera, mainCanvas);
        }

        yield return WaitBrief();
    }




    private IEnumerator AnimateMonsterAttackedDirect(ActionLogEntry entry)
    {

        Debug.Log("[Replay] MonsterAttackedDirectDamage triggered.");

        // Find the attacking monster
        var attacker = UnityEngine.Object.FindObjectsByType<CardUIBattle>(FindObjectsSortMode.None)
            .FirstOrDefault(c => c.instanceID.ToString() == entry.sourceCardID.ToString());

        if (attacker == null)
        {
            Debug.LogWarning("MonsterAttackedDirectDamage: Attacker card not found.");
            yield break;
        }

        // Find player hit point
        Transform playerHitPoint = entry.targetPlayerID == 0 ? BalleUIObject.Instance.LocalPlayerHitPoint : BalleUIObject.Instance.OpponentPlayerHitPoint;
        if (playerHitPoint == null)
        {
            Debug.LogWarning("MonsterAttackedDirectDamage: Player hit point not found.");
            yield break;
        }

        Vector3 attackerPos = attacker.transform.position + Vector3.up * 0.5f;
        Vector3 playerPos = playerHitPoint.position;

        // 1️ Draw arrow from monster to player
        GameObject arrowGO = Instantiate(arrowPrefab);
        LineRenderer lr = arrowGO.GetComponent<LineRenderer>();
        lr.SetPosition(0, attackerPos);
        lr.SetPosition(1, attackerPos);

        float duration = 2f;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            Vector3 currentPos = Vector3.Lerp(attackerPos, playerPos, t / duration);
            lr.SetPosition(1, currentPos);
            yield return null;
        }

        lr.SetPosition(1, playerPos);

        // 2️ Calculate damage amount
        int damage = entry.targetHPBefore - entry.targetHPAfter;

        // 3️ Update player HP bar
        BalleUIObject.Instance.AnimateDamageChange(
        playerID: (int)entry.targetPlayerID,   // 0 for you, 1 for opponent
        amount: -damage,                  // negative for damage
        floatingTextPrefab,
        uiCamera,
        mainCanvas
        );
        AudioManager.Instance.PlaySFX(SFXType.PlayerDamage);


        yield return new WaitForSeconds(0.3f);
        Destroy(arrowGO);

        yield return WaitBrief();
    }


    private IEnumerator AnimateShieldChargeUsed(ActionLogEntry entry)
    {
        Debug.Log("[Replay] A shield charge was used.");
        entry.value = 1;
        yield return AnimateShieldApplied(entry);
    }

    private IEnumerator AnimateShieldDepleted(ActionLogEntry entry)
    {
        AudioManager.Instance.PlaySFX(SFXType.ShieldDepleted);
        Debug.Log("[Replay] A shield was depleted.");
        entry.value = 0;
        yield return AnimateShieldApplied(entry);
    }

    private IEnumerator AnimateAmbushDestroyedMonster(ActionLogEntry entry)
    {
        AudioManager.Instance.PlaySFX(SFXType.Assassin);
        Debug.Log("[Replay] An ambush destroyed a monster.");

        yield return AnimateAttackMonsterDeclared(entry);
        entry.sourceCardID = entry.targetCardID;
        yield return AnimateDeath(entry);
        yield return WaitBrief();
    }

    private IEnumerator AnimateDamageEvaded(ActionLogEntry entry)
    {
        ///WHOOSH SOUND
        Debug.Log("[Replay] An attack was evaded.");
        yield return WaitBrief();
    }

    private IEnumerator AnimateOverkillDamage(ActionLogEntry entry)
    {
        AudioManager.Instance.PlaySFX(SFXType.PlayerDamage);
        Debug.Log("[Replay] Overkill damage was dealt.");
        yield return WaitBrief();
    }

    private IEnumerator AnimateCleaveDamage(ActionLogEntry entry)
    {
        AudioManager.Instance.PlaySFX(SFXType.MonsterDamage);
        Debug.Log("[Replay] Cleave damage was applied.");
        yield return WaitBrief();
    }

    private IEnumerator AnimateMonsterEnraged(ActionLogEntry entry)
    {
        AudioManager.Instance.PlaySFX(SFXType.Enrage);
        Debug.Log("[Replay] MonsterEnraged triggered.");

        // Find the monster card
        var monster = UnityEngine.Object.FindObjectsByType<CardUIBattle>(FindObjectsSortMode.None)
            .FirstOrDefault(c => c.instanceID.ToString() == entry.sourceCardID.ToString());

        if (monster == null)
        {
            Debug.LogWarning("MonsterEnraged: Card not found.");
            yield break;
        }

        int atkIncrease = entry.sourceATKAfter - entry.sourceATKBefore;

        if (atkIncrease <= 0)
        {
            Debug.LogWarning("MonsterEnraged: No ATK increase to animate.");
            yield break;
        }

        monster.AnimateAttackChange(atkIncrease, floatingTextPrefab, uiCamera, mainCanvas);

        yield return WaitBrief();
    }


    private IEnumerator AnimateSanctuaryBuff(ActionLogEntry entry)
    {
        AudioManager.Instance.PlaySFX(SFXType.Buff);
        Debug.Log("[Replay] A sanctuary buff was applied.");
        yield return WaitBrief();
    }

    private IEnumerator AnimateSpellsBuffed(ActionLogEntry entry)
    {
        AudioManager.Instance.PlaySFX(SFXType.SpellBuff);
        Debug.Log("[Replay] Spells were buffed.");


        var card = UnityEngine.Object.FindObjectsByType<CardUIBattle>(FindObjectsSortMode.None)
            .FirstOrDefault(c => c.instanceID.ToString() == entry.sourceCardID.ToString());

        if (card == null)
        {
            Debug.LogWarning("AttackModified: No matching CardUIBattle found.");
            yield break;
        }

        int spellBuff = entry.value;

        if (spellBuff == 0)
        {
            Debug.LogWarning("AttackModified had a value of 0 — no animation will play.");
            yield break;
        }

        // Use your unified stat animation method
        card.AnimateStatBuff(
            buffAmount: spellBuff,
            statText: card.AttackText,
            worldOffset: Vector3.up * 1.5f,
            screenOffset: new Vector2(30f, 0f), // adjust for attack side
            color: Color.yellow,
            floatingTextPrefab,
            uiCamera,
            mainCanvas
        );
        yield return WaitBrief();
    }

    private IEnumerator AnimateAssassinDestroyedMonster(ActionLogEntry entry)
    {
        AudioManager.Instance.PlaySFX(SFXType.Assassin);
        Debug.Log("[Replay] An assassin destroyed a monster.");
        yield return AnimateAttackMonsterDeclared(entry);
        entry.sourceCardID = entry.targetCardID;
        yield return AnimateDeath(entry);
        yield return WaitBrief();
    }

    private IEnumerator AnimateHarbingerDamagesOpponent(ActionLogEntry entry)
    {
        AudioManager.Instance.PlaySFX(SFXType.PlayerDamage);
        Debug.Log("[Replay] A harbinger damaged an opponent.");
        yield return AnimateMonsterAttackedDirect(entry);
    }

    private IEnumerator AnimateSpellDestroyed(ActionLogEntry entry)
    {
        Debug.Log("[Replay] A spell was destroyed.");
        yield return WaitBrief();
    }

    private IEnumerator AnimateDamageReduced(ActionLogEntry entry)
    {
        AudioManager.Instance.PlaySFX(SFXType.Absorbed);
        Debug.Log("[Replay] Damage was reduced.");
        yield return WaitBrief();
    }

    private IEnumerator AnimateAttackDirectDeclared(ActionLogEntry entry)
    {
        AudioManager.Instance.PlaySFX(SFXType.AttackDeclared);
        Debug.Log("[Replay] AttackDirectDeclared triggered.");

        // Optionally: highlight the monster attacking
        var sourceCard = UnityEngine.Object.FindObjectsByType<CardUIBattle>(FindObjectsSortMode.None)
            .FirstOrDefault(c => c.instanceID.ToString() == entry.sourceCardID.ToString());

        if (sourceCard == null)
        {
            Debug.LogWarning("AttackDirectDeclared: Source card not found.");
        }
        else
        {
            StartCoroutine(BalleUIObject.Instance.ShakeUIElement(sourceCard.transform, 0.2f));
        }

        // Display the Direct Attack message
        ShowDirectAttackMessage("Direct Attack!");

        yield return new WaitForSeconds(1.5f); // wait for message to display

        yield return WaitBrief();
    }



    public void ShowDirectAttackMessage(string message)
    {
        if (directAttackMessagePrefab == null || mainCanvas == null)
        {
            Debug.LogWarning("ShowDirectAttackMessage: Missing prefab or canvas!");
            return;
        }

        GameObject msgGO = Instantiate(directAttackMessagePrefab, mainCanvas.transform);
        TMP_Text tmp = msgGO.GetComponent<TMP_Text>();
        tmp.text = message;

        // Optional: fade out
        StartCoroutine(FadeAndDestroyMessage(msgGO, tmp));
    }

    private IEnumerator FadeAndDestroyMessage(GameObject msgGO, TMP_Text tmp)
    {
        float duration = 2f;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            tmp.alpha = Mathf.Lerp(1f, 0f, t / duration);
            yield return null;
        }

        Destroy(msgGO);
    }

    private IEnumerator AnimateAttackMonsterDeclared(ActionLogEntry entry)
    {
        AudioManager.Instance.PlaySFX(SFXType.AttackDeclared);
        Debug.Log("[Replay] AttackMonsterDeclared triggered.");

        var attacker = UnityEngine.Object.FindObjectsByType<CardUIBattle>(FindObjectsSortMode.None)
            .FirstOrDefault(c => c.instanceID.ToString() == entry.sourceCardID.ToString());

        var defender = UnityEngine.Object.FindObjectsByType<CardUIBattle>(FindObjectsSortMode.None)
            .FirstOrDefault(c => c.instanceID.ToString() == entry.targetCardID.ToString());

        if (attacker == null || defender == null)
        {
            Debug.LogWarning("AttackMonsterDeclared: Cards not found.");
            yield break;
        }

        Vector3 attackerPos = attacker.transform.position + Vector3.up * 0.5f;
        Vector3 defenderPos = defender.transform.position + Vector3.up * 0.5f;

        // Draw an arrow from attacker → defender
        GameObject arrowGO = Instantiate(arrowPrefab);
        LineRenderer lr = arrowGO.GetComponent<LineRenderer>();

        lr.SetPosition(0, attackerPos);
        lr.SetPosition(1, attackerPos);

        float t = 0f;
        float duration = 2f;
        while (t < duration)
        {
            t += Time.deltaTime;
            Vector3 currentPos = Vector3.Lerp(attackerPos, defenderPos, t / duration);
            lr.SetPosition(1, currentPos);
            yield return null;
        }

        lr.SetPosition(1, defenderPos);

        yield return new WaitForSeconds(0.2f);
        Destroy(arrowGO);
        yield return WaitBrief();
    }


    private IEnumerator AnimateNerfApplied(ActionLogEntry entry)
    {
        AudioManager.Instance.PlaySFX(SFXType.Nerf);
        Debug.Log("[Replay] A nerf was applied.");
        yield return WaitBrief();
    }

    private IEnumerator AnimatePlayerHealed(ActionLogEntry entry)
    {
        AudioManager.Instance.PlaySFX(SFXType.PlayerHealed);
        Debug.Log("[Replay] A player was healed.");
        yield return WaitBrief();
    }

    private IEnumerator AnimateThornsDamage(ActionLogEntry entry)
    {
        AudioManager.Instance.PlaySFX(SFXType.MonsterDamage);
        Debug.Log("[Replay] ThornsDamage triggered.");

        var defender = UnityEngine.Object.FindObjectsByType<CardUIBattle>(FindObjectsSortMode.None)
            .FirstOrDefault(c => c.instanceID.ToString() == entry.sourceCardID.ToString());

        var attacker = UnityEngine.Object.FindObjectsByType<CardUIBattle>(FindObjectsSortMode.None)
            .FirstOrDefault(c => c.instanceID.ToString() == entry.targetCardID.ToString());

        if (attacker == null || defender == null)
        {
            Debug.LogWarning("ThornsDamage: Cards not found.");
            yield break;
        }

        Vector3 defenderPos = defender.transform.position + Vector3.up * 0.5f;
        Vector3 attackerPos = attacker.transform.position + Vector3.up * 0.5f;

        // Arrow from defender → attacker
        GameObject arrowGO = Instantiate(arrowPrefab);
        LineRenderer lr = arrowGO.GetComponent<LineRenderer>();

        lr.SetPosition(0, defenderPos);
        lr.SetPosition(1, defenderPos);

        float t = 0f;
        float duration = 2f;
        while (t < duration)
        {
            t += Time.deltaTime;
            Vector3 currentPos = Vector3.Lerp(defenderPos, attackerPos, t / duration);
            lr.SetPosition(1, currentPos);
            yield return null;
        }

        lr.SetPosition(1, attackerPos);

        // Apply damage: attacker takes thorns damage
        int damage = entry.targetHPBefore - entry.targetHPAfter;
        if (damage > 0)
        {
            attacker.AnimateHealthChange(-damage, floatingTextPrefab, uiCamera, mainCanvas);
        }

        yield return new WaitForSeconds(0.3f);
        Destroy(arrowGO);
        yield return WaitBrief();
    }


    private IEnumerator AnimateDeathburst(ActionLogEntry entry)
    {
        AudioManager.Instance.PlaySFX(SFXType.DeathExplosion);
        Debug.Log("[Replay] Deathburst damage occurred.");
        yield return WaitBrief();
    }

    private IEnumerator AnimateMonsterSummoned(ActionLogEntry entry)
    {
        AudioManager.Instance.PlaySFX(SFXType.Summon);
        Debug.Log("[Replay] A monster was summoned.");

        if (entry.targetPlayerID == 0)
        {
            Debug.Log("Searching Player Deck");
            foreach (CardData cardData in BalleUIObject.Instance.LocalPS.deck)
            {
                if (cardData.instanceID.ToString() == entry.sourceCardID.ToString())
                {
                    Debug.Log("Card is found");
                    int index = BalleUIObject.Instance.GetZoneIndex(entry.targetLaneIndex, entry.targetZoneIndex);
                    Vector3 finalPosition = BalleUIObject.Instance.CardDropPoints[index].position; ;

                    GameObject newCardSummoned = Instantiate(cardUIObjectPrefab, finalPosition, spawnPoint.rotation);
                    CardUIObject cardUI = newCardSummoned.GetComponent<CardUIObject>();

                    if (cardUI != null)
                    {

                        cardUI.SetCardData(cardData);
                        newCardSummoned.transform.localScale = Vector3.one * cardUIScale;

                        BalleUIObject.Instance.boardCardsPlayer.Add(newCardSummoned);

                    }
                    else
                    {
                        Destroy(newCardSummoned);
                    }
                    break;
                }
            }
        }
        else
        {
            Debug.Log("Searching Opponent Deck");
            foreach (CardData cardData in BalleUIObject.Instance.OtherPS.deck)
            {
                if (cardData.instanceID.ToString() == entry.sourceCardID.ToString())
                {
                    Debug.Log("Card is found");
                    int index = BalleUIObject.Instance.GetZoneIndex(entry.targetLaneIndex, entry.targetZoneIndex);
                    Vector3 finalPosition = BalleUIObject.Instance.CardDropPointsOpponent[index].position; ;

                    GameObject newCardSummoned = Instantiate(cardUIObjectPrefab, finalPosition, spawnPoint.rotation);
                    CardUIObject cardUI = newCardSummoned.GetComponent<CardUIObject>();

                    if (cardUI != null)
                    {

                        cardUI.SetCardData(cardData);
                        newCardSummoned.transform.localScale = Vector3.one * cardUIScale;

                        BalleUIObject.Instance.boardCardsOpponent.Add(newCardSummoned);

                    }
                    else
                    {
                        Destroy(newCardSummoned);
                    }
                    break;
                }
            }
        }

        yield return WaitBrief();
    }


    private IEnumerator AnimateTokenSummoned(ActionLogEntry entry)
    {
        AudioManager.Instance.PlaySFX(SFXType.Pigeon);
        Debug.Log("[Replay] A token was summoned.");

        Vector3 finalPosition;

        int index = BalleUIObject.Instance.GetZoneIndex(entry.sourceLaneIndex, entry.sourceZoneIndex);

        if (entry.targetPlayerID == 0)
        {
            finalPosition = BalleUIObject.Instance.CardDropPoints[index].position;
            GameObject newCardSummoned = Instantiate(cardUIObjectPrefab, finalPosition, spawnPoint.rotation);
            CardUIObject cardUI = newCardSummoned.GetComponent<CardUIObject>();
            cardUI.SetPigeonCard(entry, 901); // 901 is the cardID
            BalleUIObject.Instance.boardCardsPlayer.Add(newCardSummoned);
        }

        else
        {
            finalPosition = BalleUIObject.Instance.CardDropPointsOpponent[index].position;
            GameObject newCardSummoned = Instantiate(cardUIObjectPrefab, finalPosition, spawnPoint.rotation);
            CardUIObject cardUI = newCardSummoned.GetComponent<CardUIObject>();
            cardUI.SetPigeonCard(entry, 901); // 901 is the cardID
            BalleUIObject.Instance.boardCardsOpponent.Add(newCardSummoned);
        }


        yield return WaitBrief();
    }



    private static IEnumerator WaitBrief(float delay = 1f)
    {
        yield return new WaitForSeconds(delay);
    }


}

