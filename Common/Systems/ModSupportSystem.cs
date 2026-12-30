using ChangedSpecialMod.Common.Systems.ModSupport;
using ChangedSpecialMod.Content.NPCs;
using ReLogic.OS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace ChangedSpecialMod.Common.Systems
{
    public class ModSupportSystem : ModSystem
    {
        public static ChangedSpecialMod changedMod = null;
        
        // Other
        public static Mod modBoulderBackport = null;
        // Don't need to do anything for Biome Titles

        // The min and max indecis for the extra title message added in the hjson
        private static int indexTitleMessageMin = 1;
        private static int indexTitleMessageMax = 5;

        public static List<ModSupportData> externalMods;

        // Used for dialogue
        public static Dictionary<int, string> NPCIdentifiers;

        public static List<int> AvoidTiles = new List<int>();
        public static List<int> BlackNPCFromOtherMods = new List<int>();
        public static List<int> WhiteNPCFromOtherMods = new List<int>();

        public override void Load()
        {
            changedMod = ChangedSpecialMod.Instance;
            externalMods = new List<ModSupportData>();

            // Informational
            AddExternalModSupport(ModTitles.BossChecklist, (mod, name) => new ModSupportBossChecklist(mod, name));
            AddExternalModSupport(ModTitles.MusicDisplay, (mod, name) => new ModSupportMusicDisplay(mod, name));
            AddExternalModSupport(ModTitles.Census, (mod, name) => new ModSupportCensus(mod, name));
            AddExternalModSupport(ModTitles.Wikithis, (mod, name) => new ModSupportWikiThis(mod, name));

            // Shops
            AddExternalModSupport(ModTitles.FargosMutant, (mod, name) => new ModSupportFargosMutant(mod, name));

            // Content mods
            AddExternalModSupport(ModTitles.AncientsAwakened, (mod, name) => new ModSupportAncientsAwakened(mod, name));
            AddExternalModSupport(ModTitles.Bismuth, (mod, name) => new ModSupportBismuth(mod, name));
            AddExternalModSupport(ModTitles.Calamity, (mod, name) => new ModSupportCalamity(mod, name));
            AddExternalModSupport(ModTitles.Coralite, (mod, name) => new ModSupportCoralite(mod, name));
            AddExternalModSupport(ModTitles.Redemption, (mod, name) => new ModSupportRedemption(mod, name));
            AddExternalModSupport(ModTitles.Spirit, (mod, name) => new ModSupportSpirit(mod, name));
            AddExternalModSupport(ModTitles.SpiritReforged, (mod, name) => new ModSupportSpiritReforged(mod, name));
            AddExternalModSupport(ModTitles.Spooky, (mod, name) => new ModSupportSpooky(mod, name));
            AddExternalModSupport(ModTitles.StarsModPack, (mod, name) => new ModSupportStarsModPack(mod, name));
            AddExternalModSupport(ModTitles.Thorium, (mod, name) => new ModSupportThorium(mod, name));
            AddExternalModSupport(ModTitles.Ultranium, (mod, name) => new ModSupportUltranium(mod, name));
            AddExternalModSupport(ModTitles.ShanHai, (mod, name) => new ModSupportShanHai(mod, name));

            // Race
            AddExternalModSupport(ModTitles.MrPlagueRaces, (mod, name) => new ModSupportMrPlagueRaces(mod, name));

            // Companions
            AddExternalModSupport(ModTitles.Terraguardians, (mod, name) => new ModSupportTerraGuardian(mod, name));
            AddExternalModSupport(ModTitles.PuroCompanion, (mod, name) => new ModSupportPuroSummon(mod, name));

            // Other
            AddExternalModSupport(ModTitles.LoonaNPC, (mod, name) => new ModSupportLoonaNPC(mod, name));
            modBoulderBackport = GetMod(ModTitles.BoulderBackport);

            foreach (var mod in externalMods)
            {
                try
                {
                    mod.Init();
                }
                catch (Exception ex)
                {
                    var modName = mod.modName == null ? "Unknown mod" : mod.modName;
                    Mod.Logger.Error($"{modName} Init Error: " + ex.Message);
                }
            }
        }

        private void AddExternalModSupport<T>(string modName, Func<Mod, string, T> createSupport) where T : ModSupportData
        {
            var mod = GetMod(modName);

            if (mod != null)
                externalMods.Add(createSupport(mod, modName));
        }

        public static Mod GetMod(string name)
        {
            ModLoader.TryGetMod(name, out Mod mod);
                return mod;
        }

        public static bool IsModActive(string name)
        {
            return ModLoader.TryGetMod(name, out Mod result);
        }

        public override void Unload()
        {
            changedMod = null;

            // Other
            modBoulderBackport = null;

            if (externalMods != null)
                externalMods.Clear();

            AvoidTiles = new List<int>();
            BlackNPCFromOtherMods = new List<int>();
            WhiteNPCFromOtherMods = new List<int>();

            if (Platform.Current.Type == PlatformType.Windows)
                RemoveExtraTitles();
        }

        public override void PostSetupContent()
        {
            foreach (var mod in externalMods)
            {
                try
                {
                    mod.PostSetupContent(Mod.Logger);
                }
                catch(Exception ex)
                {
                    var modName = mod.modName == null ? "Unknown mod" : mod.modName;
                    Mod.Logger.Error($"{modName} PostSetupContent Error: " + ex.Message);
                }
            }

            InitNPCIdentifiers();

            // This might fix a startup crash on MacOS, but I can't confirm this
            if (Platform.Current.Type == PlatformType.Windows)
            {
                SetupExtraTitles();
                TryUpdateTitle();
            }
        }

        public static string GetHighestWorldGenerationPassIndex(List<GenPass> passes)
        {
            string highestPassName = null;
            var highestPassIndex = -1;
            var passNames = passes.Select(x => x.Name).ToList();

            foreach (var mod in externalMods)
            {
                var passName = mod.highestWorldGenPassName;
                if (passName != null)
                {
                    var passIndex = passNames.LastIndexOf(passName);
                    if (passIndex > highestPassIndex)
                    {
                        highestPassName = passName;
                        highestPassIndex = passIndex;
                    }
                }
            }

            return highestPassName;
        }

        private void TryUpdateTitle()
        {
            MethodInfo setTitleMethod = typeof(Main).GetMethod("SetTitle", BindingFlags.Instance | BindingFlags.NonPublic);
            if (setTitleMethod != null)
                setTitleMethod.Invoke(Main.instance, null);
        }

        private void SetupExtraTitles()
        {
            var gameTitleKeys = LanguageManager.Instance.GetKeysInCategory("GameTitle");
            for (int i = indexTitleMessageMin; i <= indexTitleMessageMax; i++)
            {
                if (!gameTitleKeys.Contains($"Changed{i.ToString()}"))
                    gameTitleKeys.Add($"Changed{i.ToString()}");
            }
        }

        private void RemoveExtraTitles()
        {
            var gameTitleKeys = LanguageManager.Instance.GetKeysInCategory("GameTitle");
            for (int i = indexTitleMessageMin; i <= indexTitleMessageMax; i++)
            {
                if (gameTitleKeys.Contains($"Changed{i.ToString()}"))
                    gameTitleKeys.Remove($"Changed{i.ToString()}");
            }
        }

        private void InitNPCIdentifiers()
        {
            NPCIdentifiers = new Dictionary<int, string>()
            {
                // Vanilla
                { NPCID.Angler,         "Angler" },
                { NPCID.BestiaryGirl,   "Zoologist" },
                { NPCID.Clothier,       "Clothier" },
                { NPCID.Cyborg,         "Cyborg" },
                { NPCID.DD2Bartender,   "TavernKeep" },
                { NPCID.Demolitionist,  "Demolitionist" },
                { NPCID.Dryad,          "Dryad" },
                { NPCID.DyeTrader,      "DyeTrader" },
                { NPCID.Golfer,         "Golfer" },
                { NPCID.Guide,          "Guide" },
                { NPCID.Mechanic,       "Mechanic" },
                { NPCID.Merchant,       "Merchant" },
                { NPCID.Nurse,          "Nurse" },
                { NPCID.Painter,        "Painter" },
                { NPCID.PartyGirl,      "PartyGirl" },
                { NPCID.Pirate,         "Pirate" },
                { NPCID.SantaClaus,     "SantaClaus" },
                { NPCID.Stylist,        "Stylist" },
                { NPCID.TaxCollector,   "TaxCollector" },
                { NPCID.WitchDoctor,    "WitchDoctor" },
                { NPCID.Wizard,         "Wizard" },

                // Changed
                { ModContent.NPCType<Puro>(), "Puro" },
                { ModContent.NPCType<Prototype>(), "Prototype" },
                { ModContent.NPCType<Scientist>(), "Scientist" },
            };

            foreach (var externalMod in externalMods)
            {
                if (externalMod.townNPCIds == null)
                    continue;
                foreach (var keyPair in externalMod.townNPCIds)
                {
                    // Externalmod has them reverted
                    if (NPCIdentifiers.ContainsKey(keyPair.Value))
                        continue;
                    NPCIdentifiers.Add(keyPair.Value, keyPair.Key);
                }
            }
        }
    }
}
