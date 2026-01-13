using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

public class CardImporter : EditorWindow
{
    private TextAsset csvFile;

    [MenuItem("Tools/Import Cards from CSV")]
    public static void ShowWindow()
    {
        GetWindow<CardImporter>("CSV Card Importer");
    }

    private void OnGUI()
    {
        GUILayout.Label("Import Cards", EditorStyles.boldLabel);
        csvFile = (TextAsset)EditorGUILayout.ObjectField("TSV File", csvFile, typeof(TextAsset), false);

        if (csvFile == null)
        {
            EditorGUILayout.HelpBox("Please select a TSV file.", MessageType.Warning);
        }

        if (GUILayout.Button("Import"))
        {
            if (csvFile != null)
            {
                ImportCards(csvFile.text);
            }
            else
            {
                Debug.LogWarning("Please select a TSV file.");
            }
        }
    }

    private void ImportCards(string tsvText)
    {
        string[] lines = tsvText.Split('\n');

        for (int i = 1; i < lines.Length; i++) // skip header
        {
            string line = lines[i].Trim();
            if (string.IsNullOrWhiteSpace(line))
                continue;

            // Split by tab (\t)
            string[] cols = line.Split('\t');
            if (cols.Length < 2)
            {
                Debug.LogWarning($"Line {i} skipped: not enough columns to determine type.");
                continue;
            }


            string cardName = cols[0].Trim();
            string setStr = cols[1].Trim();
            string type = cols[2].Trim();
            string classStr = cols[3].Trim();

            CardBase.CardSet cardSet;
            switch (setStr)
            {
                case "Base":
                    cardSet = CardBase.CardSet.Base;
                    break;
                case "RPool":
                    cardSet = CardBase.CardSet.RandomPool;
                    break;
                default:
                    Debug.LogWarning($"Line {i} skipped: invalid set '{setStr}'.");
                    continue;
            }

            if (!System.Enum.TryParse(classStr, out CardBase.CardClass cardClass))
            {
                Debug.LogWarning($"Line {i} skipped: invalid class '{classStr}'.");
                continue;
            }


            if (type == "Monster")
            {
                if (cols.Length < 5)
                {
                    Debug.LogWarning($"Line {i} skipped: not enough columns for Monster.");
                    continue;
                }

                string attackStr = cols[4].Trim();
                string healthStr = cols[5].Trim();
                string tagsStr = cols.Length > 5 ? cols[6].Trim() : "";

                var card = ScriptableObject.CreateInstance<MonsterCard>();
                card.cardName = cardName;
                card.set = cardSet;
                card.cardType = CardBase.CardType.Monster;
                card.instanceID = cardName.Replace(" ", "_");
                card.cardClass = cardClass;
                card.imgID = int.Parse(cols[10].Trim());

                if (int.TryParse(attackStr, out int attack))
                    card.attack = attack;
                if (int.TryParse(healthStr, out int health))
                    card.health = health;

                card.tags = new List<MonsterCard.Tag>();
                foreach (string tag in tagsStr.Split(new[] { ',' }, System.StringSplitOptions.RemoveEmptyEntries))
                {
                    if (System.Enum.TryParse(tag.Trim(), out MonsterCard.Tag parsedTag))
                        card.tags.Add(parsedTag);
                }

                SaveAsset(card, cardName, cardClass);
            }
            else if (type == "Spell")
            {
                if (cols.Length < 9)
                {
                    Debug.LogWarning($"Line {i} skipped: not enough columns for Spell.");
                    continue;
                }

                string spellText = cols[7].Trim();
                string spellEffectStr = cols[8].Trim();
                string spellNumbersStr = cols[9].Trim();

                var card = ScriptableObject.CreateInstance<SpellCard>();
                card.cardName = cardName;
                card.set = cardSet;
                card.cardType = CardBase.CardType.Spell;
                card.instanceID = cardName.Replace(" ", "_");
                card.cardClass = cardClass;
                card.spellText = spellText;
                card.imgID = int.Parse(cols[10].Trim());

                card.spellEffectList = new List<SpellCard.SpellEffect>();
                foreach (string effect in spellEffectStr.Split(new[] { ',' }, System.StringSplitOptions.RemoveEmptyEntries))
                {
                    if (System.Enum.TryParse(effect.Trim(), out SpellCard.SpellEffect parsedEffect))
                        card.spellEffectList.Add(parsedEffect);
                }

                card.spellNumbers = new List<int>();
                foreach (string num in spellNumbersStr.Split(new[] { ',' }, System.StringSplitOptions.RemoveEmptyEntries))
                {
                    if (int.TryParse(num.Trim(), out int n))
                        card.spellNumbers.Add(n);
                }

                SaveAsset(card, cardName, cardClass);
            }

            else
            {
                Debug.LogWarning($"Line {i} skipped: unknown type '{type}'.");
            }

            AssetDatabase.Refresh();
        }
    }

    private void SaveAsset(ScriptableObject obj, string name, CardBase.CardClass cardClass)
    {
        string folderRoot = "Assets/Resources/CardData";
        string folder = $"{folderRoot}/Neutral"; // default fallback

        switch (cardClass)
        {
            case CardBase.CardClass.Chef:
            case CardBase.CardClass.Trash:
            case CardBase.CardClass.Rogue:
            case CardBase.CardClass.Paladin:
            case CardBase.CardClass.RockandRoll:
            case CardBase.CardClass.Wizard:
            case CardBase.CardClass.Zoologist:
            case CardBase.CardClass.Botanist:
                folder = $"{folderRoot}/{cardClass}";
                break;

            case CardBase.CardClass.Neutral:
            default:
                folder = $"{folderRoot}/Neutral";
                break;
        }


        if (!Directory.Exists(folder))
            Directory.CreateDirectory(folder);

        string safeName = name.Replace(' ', '_');
        string path = $"{folder}/{safeName}.asset";

        AssetDatabase.CreateAsset(obj, path);
    }
}
