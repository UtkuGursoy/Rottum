using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class DeckEffectManager : MonoBehaviour
{
    public static DeckEffectManager Instance;

    private List<DeckEffect> effectPool;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // Only one instance allowed
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);


        effectPool = new List<DeckEffect>
        {
            // Add more here
        };

        effectPool.AddRange(basicBoostMonsterEffects());
        effectPool.AddRange(selectedBoostEffects());
        effectPool.AddRange(basicGiveTagEffects());
        effectPool.AddRange(selectedGiveTagEffects());  
    }

    public List<DeckEffectData> GetRandomEffectData(int count)
    {
        return effectPool
            .OrderBy(_ => UnityEngine.Random.value)
            .Take(count)
            .Select(effect => effect.ToData())
            .ToList();
    }

    public List<DeckEffect> GetRandomEffect(int count)
    {
        return effectPool
            .OrderBy(_ => UnityEngine.Random.value)
            .Take(count)
            .ToList();
    }

    public List<DeckEffect> GetEffectData()
    {
        return effectPool;
    }

    private List<DeckEffect> basicBoostMonsterEffects()
    {
        var effects = new List<DeckEffect>();

        int[] monsterCounts = { 3, 4, 5, 6 };
        int[] atkBoosts = { -2, -1, 3, 3, 4, 5, 6 };
        int[] healthBoosts = { 2, 3, 4, 5, 6 };

        foreach (var numMonsters in monsterCounts)
        {
            foreach (var atk in atkBoosts)
            {
                foreach (var hp in healthBoosts)
                {
                    if (atk == 0 && hp == 0)
                        continue;

                    effects.Add(new BoostMonstersEffect(numMonsters, atk, hp));
                }
            }
        }
        return effects;
    }

    private List<DeckEffect> selectedBoostEffects()
    {
        var effects = new List<DeckEffect>();

        int[] numMonsters = { 3,4,5 };
        int[] atkBoosts = { 1, 2, 3, 4, 5 };
        int[] healthBoosts = { 1, 2, 3 };

        foreach (var atk in atkBoosts)
        {
            foreach (var hp in healthBoosts)
            {
                if (atk == 0 && hp == 0)
                    continue;
                foreach (var num in numMonsters)
                {
                    effects.Add(new BoostSelectedMonstersEffect(num,atk, hp));
                }
                
            }
        }

        return effects;
    }

    private List<DeckEffect> basicGiveTagEffects()
    {
        var effects = new List<DeckEffect>();

        var (tier1, tier2, tier3, tier4) = MonsterTagTiers.GetTieredTags();

        // For 1 card tags (Tier 1)
        foreach (var tag in tier1)
        {
            effects.Add(new GiveTagsEffect(2, tag));
        }

        // For 2 card tags (Tier 2)
        foreach (var tag in tier2)
        {
            effects.Add(new GiveTagsEffect(3, tag));
        }

        // For 3 card tags (Tier 3)
        foreach (var tag in tier3)
        {
            effects.Add(new GiveTagsEffect(4, tag));
        }

        // For 4 card tags (Tier 4)
        foreach (var tag in tier4)
        {
            effects.Add(new GiveTagsEffect(5, tag));
        }

        return effects;
    }

    private List<DeckEffect> selectedGiveTagEffects()
    {
        var effects = new List<DeckEffect>();

        var (tier1, tier2, tier3, tier4) = MonsterTagTiers.GetTieredTags();

        // For tier 1 tags, select 1 card
        foreach (var tag in tier1)
        {
            effects.Add(new GiveSelectedTagsEffect(1, tag));
        }

        // For tier 2 tags, select 2 cards
        foreach (var tag in tier2)
        {
            effects.Add(new GiveSelectedTagsEffect(2, tag));
        }

        // For tier 3 tags, select 3 cards
        foreach (var tag in tier3)
        {
            effects.Add(new GiveSelectedTagsEffect(3, tag));
        }

        // For tier 4 tags, select 4 cards
        foreach (var tag in tier4)
        {
            effects.Add(new GiveSelectedTagsEffect(4, tag));
        }

        return effects;
    }

    public List<DeckEffect> GetOneOfEachEffectType()
    {
        var result = new List<DeckEffect>();

        // Helper function to get one random effect of a given type
        DeckEffect GetRandomEffectOfType<T>() where T : DeckEffect
        {
            var effectsOfType = effectPool.OfType<T>().ToList();
            if (effectsOfType.Count == 0)
                return null;

            int index = UnityEngine.Random.Range(0, effectsOfType.Count);
            return effectsOfType[index];
        }

        var boostSelected = GetRandomEffectOfType<BoostSelectedMonstersEffect>();
        var boostMonsters = GetRandomEffectOfType<BoostMonstersEffect>();
        var giveTagSelected = GetRandomEffectOfType<GiveSelectedTagsEffect>();
        var giveTag = GetRandomEffectOfType<GiveTagsEffect>();

        if (boostSelected != null) result.Add(boostSelected);
        if (boostMonsters != null) result.Add(boostMonsters);
        if (giveTagSelected != null) result.Add(giveTagSelected);
        if (giveTag != null) result.Add(giveTag);

        return result;
    }



    public DeckEffect GetEffectByID(string effectID)
    {
        return effectPool.FirstOrDefault(e => e.EffectID == effectID);
    }

}