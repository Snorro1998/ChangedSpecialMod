using ChangedSpecialMod.Utilities;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Terraria.Localization;

namespace ChangedSpecialMod.Content.NPCs
{
    public class DialogueObject
    {
        private readonly string basePath;
        private string CharacterName;
        private List<DialogueElement> Dialogue = new List<DialogueElement>();
        private Dictionary<string, string> KeyWords = new Dictionary<string, string>();

        public DialogueObject(string characterName, List<DialogueElement> dialogue)
        {
            basePath = "Mods.ChangedSpecialMod.NPCs.Dialogue";
            CharacterName = characterName;

            if (dialogue == null)
                Dialogue = new List<DialogueElement>();
            else
            {
                var filteredList = new List<DialogueElement>();
                foreach (var element in dialogue)
                {
                    var diaPath = $"{basePath}.{CharacterName}.{element.Dialogue}";
                    if (!string.IsNullOrWhiteSpace(element.FullPath))
                        diaPath = element.FullPath;

                    if (Language.Exists(diaPath))
                        filteredList.Add(element);
                }
                Dialogue = filteredList;
            }

            //Dialogue = dialogue ?? new List<DialogueElement>();
            ChangedUtils.Shuffle(Dialogue);
        }

        public DialogueObject(string npcName, string eventName)
        {
            var elems = ChangedUtils.GetNPCChats(npcName, eventName);
            var filteredList = new List<DialogueElement>();

            foreach (var elem in elems)
            {
                var diaPath = elem.Key;
                var diaElem = new DialogueElement("nothing", "Talk", diaPath);
                filteredList.Add(diaElem);
            }

            Dialogue = filteredList;
            ChangedUtils.Shuffle(Dialogue);
        }

        public void Append(string npcName, string eventName)
        {
            var elems = ChangedUtils.GetNPCChats(npcName, eventName);
            var filteredList = new List<DialogueElement>();

            foreach (var elem in elems)
            {
                var diaPath = elem.Key;
                var diaElem = new DialogueElement("nothing", "Talk", diaPath);
                filteredList.Add(diaElem);
            }

            Dialogue.AddRange(filteredList);
            ChangedUtils.Shuffle(Dialogue);
        }

        public void AppendFromExternalMods(string npcName, string eventName = null)
        {
            var elems = ChangedUtils.GetNPCChatsFromExternalMods(npcName, eventName);
            if (elems == null)
                return;
            var filteredList = new List<DialogueElement>();

            foreach (var elem in elems)
            {
                var diaPath = elem.Key;
                var diaElem = new DialogueElement("nothing", "Talk", diaPath);
                filteredList.Add(diaElem);
            }

            Dialogue.AddRange(filteredList);
            ChangedUtils.Shuffle(Dialogue);
        }

        // Keywords can often change so we don't set it during creation. For example when an NPC dies it should not pick an option with his name anymore
        public (string, string) GetDialogue(Dictionary<string, string> keyWords)
        {
            if (keyWords != null) KeyWords = keyWords;
            var length = Dialogue.Count;
            if (length == 0) return (null, null);

            // Iterate all dialogue options
            for (var i = 0; i < length; i++)
            {
                var strKey = Dialogue.First();
                var diaPath = $"{basePath}.{CharacterName}.{strKey.Dialogue}";
                if (!string.IsNullOrWhiteSpace(strKey.FullPath))
                    diaPath = strKey.FullPath;
                var str = Language.GetTextValue(diaPath);

                Dialogue.RemoveAt(0);
                Dialogue.Add(strKey);

                // Get all variables from the string which are formatted like {0}, {1}, {2}
                var matches = Regex.Matches(str, @"\{([^}]*)\}");
                List<string> keys = matches.Cast<Match>().Select(m => m.Groups[1].Value).ToList();
                if (keys != null && keys.Count > 0)
                {
                    var failed = false;
                    foreach (var key in keys)
                    {
                        if (!KeyWords.ContainsKey(key))
                        {
                            failed = true;
                            break;
                        }
                        str = str.Replace("{" + key + "}", KeyWords[key]);
                    }
                    if (!failed) return (str, strKey.Emotion);
                }
                else
                {
                    return (str, strKey.Emotion);
                }
            }
            return (null, null);
        }
    }
}
