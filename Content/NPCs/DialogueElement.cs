using System.Text.RegularExpressions;
using Terraria.Localization;

namespace ChangedSpecialMod.Content.NPCs
{
    public class DialogueElement
    {
        public string Dialogue;
        public string Emotion;
        public string FullPath;

        public DialogueElement(string dialogue, string emotion = "Talk", string fullPath = null)
        {
            Dialogue = dialogue;
            FullPath = fullPath;

            if (!string.IsNullOrWhiteSpace(fullPath))
            {
                var str = Language.GetTextValue(fullPath);
                Match match = Regex.Match(str, @"\{Emotion(.*?)\}");
                if (match.Success)
                    Emotion = match.Groups[1].Value;
                else
                    Emotion = emotion;
            }
            else
            {
                Emotion = emotion;
            }
        }
    }
}
