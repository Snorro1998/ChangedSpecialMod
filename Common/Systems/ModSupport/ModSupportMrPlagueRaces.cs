using System;
using System.Collections.Generic;
using System.Reflection;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ChangedSpecialMod.Common.Systems.ModSupport
{
    public class ModSupportMrPlagueRaces : ModSupportData
    {
        public ModSupportMrPlagueRaces(Mod mod, string modName) : base(mod, modName) { }

        public override void AddChatKeywords(NPC npc)
        {
            var player = Main.LocalPlayer;
            var raceName = GetMrPlaguesRaceDisplayName(player);

            if (raceName == null)
                raceName = Language.GetTextValue("Mods.ChangedSpecialMod.Races.Other.Human");

            NPCChatTagSystem.AddIf(true, "PlayerRace", raceName);
        }

        public string GetMrPlaguesRaceDisplayName(Player player)
        {
            try
            {
                Type modPlayerType = mod.Code.GetType("MrPlagueRaces.MrPlagueRacesPlayer");

                if (modPlayerType == null)
                    return null;

                // Find MrPlaguesRaces' PlayerMod attached to this player.
                ModPlayer modPlayer = null;

                foreach (ModPlayer mp in player.ModPlayers)
                {
                    if (mp.GetType() == modPlayerType)
                    {
                        modPlayer = mp;
                        break;
                    }
                }

                // Get the race field
                FieldInfo raceField = modPlayerType.GetField(
                    "race",
                    BindingFlags.Public | BindingFlags.Instance
                );

                object race = raceField?.GetValue(modPlayer);

                if (race == null)
                    return null;

                // Get the RaceDisplayName property of the race
                FieldInfo displayNameProperty = race.GetType().GetField(
                    "DisplayName",
                    BindingFlags.Public | BindingFlags.Instance
                );

                if (displayNameProperty == null)
                    return null;

                var result = displayNameProperty?.GetValue(race) as string;

                if (result != null)
                {
                    result = DetermineRaceName(player, result);
                }
                // Check the name field of the race if displayname is empty (which is true for ZeraoraRace mod)
                else
                {
                    // Get the RaceDisplayName property
                    PropertyInfo nameProperty = race.GetType().GetProperty(
                        "Name",
                        BindingFlags.Public | BindingFlags.Instance
                    );

                    if (nameProperty == null)
                        return null;

                    result = nameProperty?.GetValue(race) as string;
                    result = DetermineRaceName(player, result);
                }

                return result;
            }
            catch
            {
                return null;
            }
        }

        public static string DetermineRaceName(Player player, string name)
        {
            if (name == null)
                return null;

            // Remove color tag so the text doesn't appear in a different color
            name = StringUtils.RemoveColorTag(name);
            name = name.ToLower();
            name = RemovePrefix(name);
            name = name.Trim();

            switch (name)
            {
                case "buzzling":
                    name = "bee";
                    break;
                case "hyenid":
                    name = "hyena";
                    break;
                case "mausling":
                    name = "mouse";
                    break;
                case "merfolk":
                    name = player.Male ? "merfolk male" : "merfolk female";
                    break;
                case "mushfolk":
                    name = player.Male ? "mushfolk male" : "mushfolk female";
                    break;
                case "Otterian":
                    name = "otter";
                    break;
                case "serpentfolk":
                    name = "serpent";
                    break;
                case "betsy":
                    name = "dragon";
                    break;
                case "fenrir":
                    name = "wolf";
                    break;
                default:
                    break;
            }

            var localizationName = StringUtils.ToPascalCase(name);
            if (localizationName != null)
            {
                var categories = new List<string>()
                {
                    "Animals",
                    "Fantasy",
                    "Furry",
                    "Minecraft",
                    "Pokemon",
                    "Other"
                };

                foreach (var category in categories)
                {
                    var path = $"Mods.ChangedSpecialMod.Races.{category}.{localizationName}";
                    if (Language.Exists(path))
                    {
                        name = Language.GetTextValue(path);
                        break;
                    }
                }
            }

            return name;
        }

        public static string RemovePrefix(string name)
        {
            if (string.IsNullOrEmpty(name))
                return name;

            // Clean up names used in Turtlerens
            // Would be cleaner if we replaced all ' characters, but maybe other race mods use them too
            // Examples:
            // l'il dragon
            // t'iny raptor
            // b'ig dragon
            // big fuzzy bunny
            return name
                .Replace("l'il ", "")
                .Replace("t'iny ", "")
                .Replace("b'ig ", "")
                .Replace("big ", "")
                .Replace("fuzzy ", "");
        }
    }
}
