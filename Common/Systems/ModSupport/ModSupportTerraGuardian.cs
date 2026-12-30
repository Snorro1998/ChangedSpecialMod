using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Terraria;
using Terraria.ModLoader;

namespace ChangedSpecialMod.Common.Systems.ModSupport
{
    public class TerraGuardianCompanion
    {
        public string name;
        public string nickname;
        public float scale;
        public bool male;
        public bool inPlayerParty;  // If they are currently following the player
        public bool hasBeenMet;     // If they have moved in, aka are listed in the housing menu

        public static List<string> NonFurryNames = new List<string>()
        {
            "michelle",
            "nemesis"
        };
        
        public bool IsFurry()
        {
            return !NonFurryNames.Contains(name.ToLower());
        }

        public bool IsSmall()
        {
            return scale < 0.8f;
        }

        public bool IsNormalSized()
        {
            return scale >= 0.8f;
        }

        public bool IsMacro()
        {
            return scale >= 3;
        }
    }

    public class ModSupportTerraGuardian : ModSupportData
    {
        public ModSupportTerraGuardian(Mod mod, string modName) : base(mod, modName) { }

        public override void AddChatKeywords(NPC npc)
        {
            NPCChatTagSystem.AddIf(true, "ModTG", string.Empty);

            var companions = GetAllTerraGuardians();
            var companionsInParty = companions.Where(x => x.inPlayerParty).ToList();
            var companionsCanTalkAbout = companions.Where(x => x.inPlayerParty || x.hasBeenMet).ToList();

            if (companionsInParty.Count() > 0)
            {
                NPCChatTagSystem.AddIf(true, $"PlayerHasTerraGuardian", string.Empty);
                var nCompanionsInParty = companionsInParty.Count();
                var furries = companionsInParty.Where(x => x.IsFurry());
                var nFurries = furries.Count();

                var bigFurries = furries.Where(x => x.IsNormalSized());
                var bigFurryMen = bigFurries.Where(x => x.male);
                var bigFurryWomen = bigFurries.Where(x => !x.male);

                var nBigFurries = bigFurries.Count();
                var nBigFurryMen = bigFurryMen.Count();
                var nBigFurryWomen = bigFurryWomen.Count();

                var smallFurries = furries.Where(x => x.IsSmall());
                var smallFurryMen = smallFurries.Where(x => x.male);
                var smallFurryWomen = smallFurries.Where(x => !x.male);

                var nSmallFurries = smallFurries.Count();
                var nSmallFurryMen = smallFurryMen.Count();
                var nSmallFurryWomen = smallFurryWomen.Count();

                // Dr K can tease you by saying: You like (big) furries, dont you?
                if (nFurries > 2)
                {
                    // Big furries
                    if (nBigFurries >= nSmallFurries)
                    {
                        if (nBigFurryMen >= 2 * nBigFurryWomen && nBigFurryMen > 2)
                            NPCChatTagSystem.AddIf(true, "PlayerPartyBigFurryMen", string.Empty);
                        else if (nBigFurryWomen >= 2 * nBigFurryMen && nBigFurryWomen > 2)
                            NPCChatTagSystem.AddIf(true, "PlayerPartyBigFurryWomen", string.Empty);
                        else
                            NPCChatTagSystem.AddIf(true, "PlayerPartyBigFurries", string.Empty);
                    }
                    // Small furries
                    else
                    {
                        if (nSmallFurryMen >= 2 * nSmallFurryWomen && nSmallFurryMen > 2)
                            NPCChatTagSystem.AddIf(true, "PlayerPartySmallFurryMen", string.Empty);
                        else if (nSmallFurryWomen >= 2 * nSmallFurryMen && nSmallFurryWomen > 2)
                            NPCChatTagSystem.AddIf(true, "PlayerPartySmallFurryWomen", string.Empty);
                        else
                            NPCChatTagSystem.AddIf(true, "PlayerPartySmallFurries", string.Empty);

                        if (nSmallFurries == nFurries)
                            NPCChatTagSystem.AddIf(true, "PlayerPartyAllShrunkenFurries", string.Empty);
                    }
                }
            }

            if (companionsCanTalkAbout.Count > 0)
            {
                foreach (var companion in companionsCanTalkAbout)
                {
                    var companionName = companion.name;
                    var companionNickName = companion.nickname;

                    if (companion.IsFurry())
                    {
                        var macroFurryMan = companion.IsMacro() && companion.male;
                        var macroFurryWoman = companion.IsMacro() && !companion.male;

                        NPCChatTagSystem.AddIf(macroFurryMan, "MacroFurryManPresent", string.Empty);
                        NPCChatTagSystem.AddIf(macroFurryWoman, "MacroFurryWomanPresent", string.Empty);
                        NPCChatTagSystem.AddIf(macroFurryMan || macroFurryWoman, "MacroTerraGuardianName", companionNickName);
                    }

                    NPCChatTagSystem.AddIf(true, $"TerraGuardian{companionName}Present", string.Empty);
                    NPCChatTagSystem.AddIf(true, $"TerraGuardian{companionName}Name", companionNickName);
                }
            }
        }

        public List<TerraGuardianCompanion> GetAllTerraGuardians()
        {
            var companionsInParty = GetCompanionsInPlayerParty();
            var otherCompanions = GetTerraGuardianCompanions();

            var allCompanions = companionsInParty;
            foreach (var companion in otherCompanions)
            {
                if (!allCompanions.Any(x => x.name == companion.name))
                    allCompanions.Add(companion);
            }

            return allCompanions;
        }

        public List<TerraGuardianCompanion> GetTerraGuardianCompanions()
        {
            var result = new List<TerraGuardianCompanion>();

            if (mod == null)
                return result;

            try
            {
                Type worldModType = mod.Code.GetType("terraguardians.WorldMod");

                FieldInfo companionNPCsfield = worldModType.GetField(
                    "CompanionNPCs",
                    BindingFlags.Public | BindingFlags.Static
                );

                if (companionNPCsfield != null)
                {
                    var companions = companionNPCsfield.GetValue(null) as System.Collections.IList;
                    var companionNamesInParty = GetCompanionNamesInPlayerParty();

                    if (companions == null)
                        return result;

                    for (int i = 0; i < companions.Count; i++)
                    {
                        var companion = companions[i];
                        if (companion != null)
                        {
                            var hasBeenMetProperty = companion.GetType().GetProperty("HasBeenMet");
                            bool hasBeenMet = (bool)(hasBeenMetProperty?.GetValue(companion) ?? false);

                            var nameProperty = companion.GetType().GetProperty("GetRealName");
                            if (nameProperty != null)
                            {
                                string name = nameProperty.GetValue(companion) as string;
                                if (name != null)
                                {
                                    var nickname = name;
                                    var companionPlayer = companion as Player;

                                    if (companionPlayer != null)
                                        nickname = companionPlayer.name;

                                    var scaleField = companion.GetType().GetField("Scale");
                                    float scale = (float)(scaleField?.GetValue(companion) ?? 1f);

                                    int gender = 0;
                                    var genderProperty = companion.GetType().GetProperty("Genders");
                                    if (genderProperty != null)
                                    {
                                        object genderObject = genderProperty.GetValue(companion);
                                        gender = Convert.ToInt32(genderObject);
                                    }

                                    var companionObj = new TerraGuardianCompanion()
                                    {
                                        name = name,
                                        nickname = nickname,
                                        scale = scale,
                                        male = gender == 0,
                                        hasBeenMet = hasBeenMet,
                                        inPlayerParty = false
                                    };

                                    result.Add(companionObj);
                                }
                            }
                        }
                    }
                }

                return result;
            }
            catch
            {
                return result;
            }
        }

        public List<TerraGuardianCompanion> GetCompanionsInPlayerParty()
        {
            var result = new List<TerraGuardianCompanion>();

            if (mod == null)
                return result;

            // NPC chats are only done locally, so this is okay to do
            var player = Main.LocalPlayer;

            try
            {
                Type playerModType = mod.Code.GetType("terraguardians.PlayerMod");

                if (playerModType == null)
                    return result;

                // Find TerraGuardians' PlayerMod attached to this player.
                ModPlayer modPlayer = null;

                foreach (ModPlayer mp in player.ModPlayers)
                {
                    if (mp.GetType() == playerModType)
                    {
                        modPlayer = mp;
                        break;
                    }
                }

                if (modPlayer == null)
                    return result;

                // Get the private SummonedCompanions field.
                var field = playerModType.GetField(
                    "SummonedCompanions",
                    BindingFlags.Instance |
                    BindingFlags.NonPublic
                );

                if (field == null)
                    return result;

                Array companions = field.GetValue(modPlayer) as Array;

                if (companions == null)
                    return result;

                // Check whether any companion is actually present.
                for (int i = 0; i < companions.Length; i++)
                {
                    var companion = companions.GetValue(i);
                    if (companion != null)
                    {
                        var hasBeenMetProperty = companion.GetType().GetProperty("HasBeenMet");
                        bool hasBeenMet = (bool)(hasBeenMetProperty?.GetValue(companion) ?? false);

                        var nameProperty = companion.GetType().GetProperty("GetRealName");
                        if (nameProperty != null)
                        {
                            string name = nameProperty.GetValue(companion) as string;

                            if (name != null)
                            {
                                var nickname = name;
                                var companionPlayer = companion as Player;

                                if (companionPlayer != null)
                                    nickname = companionPlayer.name;

                                var scaleField = companion.GetType().GetField("Scale");
                                float scale = (float)(scaleField?.GetValue(companion) ?? 1f);

                                int gender = 0;
                                var genderProperty = companion.GetType().GetProperty("Genders");
                                if (genderProperty != null)
                                {
                                    object genderObject = genderProperty.GetValue(companion);
                                    gender = Convert.ToInt32(genderObject);
                                }

                                var companionObj = new TerraGuardianCompanion()
                                {
                                    name = name,
                                    nickname = nickname,
                                    scale = scale,
                                    male = gender == 0,
                                    hasBeenMet = hasBeenMet,
                                    inPlayerParty = true
                                };

                                result.Add(companionObj);
                            }
                        }
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                return result;
            }
        }

        public List<string> GetCompanionNamesInPlayerParty()
        {
            var result = new List<string>();

            if (mod == null)
                return result;

            // NPC chats are only done locally, so this is okay to do
            var player = Main.LocalPlayer;

            try
            {
                Type playerModType = mod.Code.GetType("terraguardians.PlayerMod");

                if (playerModType == null)
                    return result;

                // Find TerraGuardians' PlayerMod attached to this player.
                ModPlayer modPlayer = null;

                foreach (ModPlayer mp in player.ModPlayers)
                {
                    if (mp.GetType() == playerModType)
                    {
                        modPlayer = mp;
                        break;
                    }
                }

                if (modPlayer == null)
                    return result;

                // Get the private SummonedCompanions field.
                var field = playerModType.GetField(
                    "SummonedCompanions",
                    BindingFlags.Instance |
                    BindingFlags.NonPublic
                );

                if (field == null)
                    return result;

                Array companions = field.GetValue(modPlayer) as Array;

                if (companions == null)
                    return result;

                // Check whether any companion is actually present.
                for (int i = 0; i < companions.Length; i++)
                {
                    var companion = companions.GetValue(i);
                    if (companion != null)
                    {
                        var nameProperty = companion.GetType().GetProperty("GetRealName");

                        if (nameProperty != null)
                        {
                            string name = nameProperty.GetValue(companion) as string;
                            if (name != null)
                            {
                                result.Add(name);
                            }
                        }
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                return result;
            }
        }
    }
}
