using ChangedSpecialMod.Common.Configs;
using ChangedSpecialMod.Common.Systems.ModSupport;
using ChangedSpecialMod.Content.Items.Food;
using ChangedSpecialMod.Content.Items.Weapons;
using ChangedSpecialMod.Content.NPCs;
using ChangedSpecialMod.Content.Projectiles;
using ChangedSpecialMod.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ChangedSpecialMod.Common.Systems
{
    public static class NPCChatTagSystem
    {
        public static Dictionary<string, string> keyWords = new Dictionary<string, string>() { };

        // It is a bit silly to call this with the condition set to true instead of
        // directly adding it, but there was once a bug that the chatbox would not
        // appear, because it tried to insert a duplicate key, making it crash
        // That was a serious bug and I don't want it to happen again
        public static void AddIf(bool condition, string key, string value = "")
        {
            if (condition && !keyWords.ContainsKey(key))
                keyWords.Add(key, value);
        }

        public static Dictionary<string, string> GetChatKeyWords(NPC npc)
        {
            try
            {
                keyWords = new Dictionary<string, string>();

                AddIf(true, "EmotionDerp");
                AddIf(true, "EmotionEmbarrassed");
                AddIf(true, "EmotionEvil");
                AddIf(true, "EmotionHappy");
                AddIf(true, "EmotionLove");
                AddIf(true, "EmotionNaughty");
                AddIf(true, "EmotionNeutral");
                AddIf(true, "EmotionQuestion");
                AddIf(true, "EmotionShocked");
                AddIf(true, "EmotionTired");

                AddNPCIdentifiers();

                foreach (var mod in ModSupportSystem.externalMods)
                {
                    if (mod == null)
                        continue;

                    mod.AddChatKeywords(npc);
                }

                AddDownedBosses();

                // You can't date Town NPCs, but they have some extra dialogue
                AddIf(ModSupportSystem.IsModActive(ModTitles.DateMod), "TDateMod", string.Empty);
                // Dr K can talk about the underground lab (TeoChrome)
                AddIf(ModSupportSystem.IsModActive(ModTitles.Redemption), "ModRedemption", string.Empty);

                AddNearbyObjects(npc);

                var player = Main.LocalPlayer;
                if (player != null)
                {
                    // Used "human" if no race mod is enabled
                    // If there is a race mod enabled, GetChatKeywords from MrPlague ModSupport will handle this
                    if (!ModSupportSystem.IsModActive(ModTitles.MrPlagueRaces))
                    {
                        var raceName = Language.GetTextValue("Mods.ChangedSpecialMod.Races.Other.Human");
                        AddIf(true, "PlayerRace", raceName);
                    }

                    AddIf(true, "NamePlayer", player.name);
                    AddItems(player);
                    AddClothes(player);
                    AddPetLicenses();

                    var changedPlayer = player.ChangedPlayer();
                    AddTransfur(changedPlayer);

                    // Iterate projectile list
                    foreach (var projectile in Main.ActiveProjectiles)
                    {
                        if (projectile.type == ModContent.ProjectileType<PurrpurrStaffProjectile>() && projectile.owner == Main.myPlayer)
                        {
                            AddIf(true, "PlayerHasPurrpurr", string.Empty);
                            break;
                        }
                    }
                }

                AddBiomes();
                AddWeather();
                AddHoliday();

                return keyWords;
            }
            catch (Exception e)
            {
                ChangedSpecialMod.Instance.Logger.Error("GetChatKeywords crashed: " + e.Message);
                return keyWords;
            }
        }

        public static void AddDownedBosses()
        {
            // Get vanilla and mod bosses slain
            var bossProgressionLists = BossProgressionSystem.bossProgressionLists;
            if (bossProgressionLists != null && bossProgressionLists.Count > 0)
            {
                // Old. It only has Vanilla and Changed bosses now
                foreach (var bossList in BossProgressionSystem.bossProgressionLists)
                {
                    var bosses = bossList.bosses;
                    if (bosses != null && bosses.Count > 0)
                    {
                        var bossesDowned = bosses.Where(x => x.downed).ToList();
                        foreach (var boss in bossesDowned)
                        {
                            if (!string.IsNullOrEmpty(boss.bossName))
                                AddIf(true, $"Downed{boss.bossName}");
                        }
                        var bossesNotDowned = bosses.Where(x => !x.downed).ToList();
                    }
                }
            }

            var externalMods = ModSupportSystem.externalMods;
            if (externalMods != null && externalMods.Count > 0)
            {
                foreach (var mod in ModSupportSystem.externalMods)
                {
                    if (mod == null)
                        continue;

                    var bossList = mod.bossProgressionList;
                    if (bossList == null)
                        continue;

                    var prefix = bossList.modName != null && bossList.modName != "Terraria" ? $"Mod{bossList.modName}" : string.Empty;
                    var bosses = bossList.bosses;
                    if (bosses != null && bosses.Count > 0)
                    {
                        var bossesDowned = bosses.Where(x => x.downed).ToList();
                        foreach (var boss in bossesDowned)
                        {
                            if (!string.IsNullOrEmpty(boss.bossName))
                                AddIf(true, $"{prefix}Downed{boss.bossName}");
                        }
                        var bossesNotDowned = bosses.Where(x => !x.downed).ToList();
                    }
                }
            }
        }

        public static void AddHoliday()
        {
            // Seasons
            if (ChangedSpecialModClientConfig.Instance.Holidays)
            {
                string seasonKeyWord = null;
                switch (SeasonSystem.season)
                {
                    case SeasonalEvent.Valentine:
                        seasonKeyWord = "Valentine";
                        break;
                    case SeasonalEvent.Easter:
                        seasonKeyWord = "Easter";
                        break;
                    case SeasonalEvent.Oktoberfest:
                        seasonKeyWord = "Oktoberfest";
                        break;
                    case SeasonalEvent.Halloween:
                        seasonKeyWord = "Halloween";
                        break;
                    case SeasonalEvent.XMas:
                        seasonKeyWord = "Xmas";
                        break;
                }
                if (seasonKeyWord != null)
                {
                    AddIf(true, seasonKeyWord, string.Empty);
                }
            }
        }

        public static void AddWeather()
        {
            AddIf(Main.IsItRaining, "Rain");
            AddIf(Main.IsItStorming, "Thunder");
            AddIf(ChangedUtils.IsItWindy(), "Windy");
        }

        public static void AddBiomes()
        {
            // World evil
            var hasCrimson = WorldGen.tBlood > 0;
            var hasCorruption = WorldGen.tEvil > 0;
            var bothWorldEvils = hasCrimson && hasCorruption;

            AddIf(hasCrimson, "Crimson");
            AddIf(hasCorruption, "Corruption");
            AddIf(bothWorldEvils, "BothWorldEvils1");
            AddIf(!bothWorldEvils, "SingleWorldEvil");

            var hasLatex = WorldTileCountSystem.tLatex > 0;
            AddIf(hasLatex, "Latex");
            AddIf(!hasLatex, "NoLatex");

            AddIf(WorldGen.tGood > 0, "Hallow");
            AddIf(WorldTileCountSystem.WorldIsPure(), "Pure");
        }

        public static void AddItems(Player player)
        {
            var hasNormalBook = player.HasItem(ItemID.Book);
            var hasBookOfSkulls = player.HasItem(ItemID.BookofSkulls);
            var hasWaterBolt = player.HasItem(ItemID.WaterBolt);
            var hasDemonScythe = player.HasItem(ItemID.DemonScythe);

            var hasCrystalStorm = player.HasItem(ItemID.CrystalStorm);
            var hasCursedFlames = player.HasItem(ItemID.CursedFlames);
            var hasGoldenShower = player.HasItem(ItemID.GoldenShower);
            var hasRazorblade = player.HasItem(ItemID.RazorbladeTyphoon);
            var hasMagnetSphere = player.HasItem(ItemID.MagnetSphere);
            var hasLunarFlare = player.HasItem(ItemID.LunarFlareBook);

            var hasAnyBook = (hasNormalBook || hasBookOfSkulls || hasWaterBolt || hasDemonScythe || hasCrystalStorm || hasCursedFlames ||
                hasGoldenShower || hasRazorblade || hasMagnetSphere || hasLunarFlare);

            AddIf(hasAnyBook, "PlayerHasBook");
            AddIf(hasBookOfSkulls, "PlayerHasBookOfSkulls");
            AddIf(hasWaterBolt, "PlayerHasWaterBolt");
            AddIf(hasGoldenShower, "PlayerHasGoldenShower");

            var orangeItem = player.inventory.FirstOrDefault(x => x.type == ModContent.ItemType<Orange>());
            if (orangeItem != null)
            {
                AddIf(true, "PlayerHasOrange", string.Empty);
                if (orangeItem.stack >= 20)
                    AddIf(true, "PlayerHasManyOranges", string.Empty);
            }

            var hasFartGun = player.HasItem(ModContent.ItemType<FartGun>());
            AddIf(hasFartGun, "PlayerHasFartGun", string.Empty);
        }

        public static void AddClothes(Player player)
        {
            var wearingPartyHat = player.armor.Any(item => item.type == ItemID.PartyHat);
            if (!wearingPartyHat)
                AddIf(true, "PlayerHasNoPartyHat", string.Empty);
            if (ChangedUtils.PlayerIsWearingBalloon(player))
                AddIf(true, "PlayerIsWearingBalloon", string.Empty);
            if (ChangedUtils.PlayerIsWearingWeddingDress(player))
                AddIf(true, "PlayerIsWearingWeddingDress", string.Empty);
        }

        // Only dog is currently used
        public static void AddPetLicenses()
        {
            AddIf(NPC.boughtBunny, "HasBunnyLicense");
            AddIf(NPC.boughtCat, "HasCatLicense");
            AddIf(NPC.boughtDog, "HasDogLicense");
        }

        public static void AddTransfur(ChangedSpecialModPlayer changedPlayer)
        {
            // Transfur
            var playerTransfur = changedPlayer.TransfurTypeCurrent;

            if (playerTransfur != null)
            {
                var transfurBlackGoop = playerTransfur.npcType == ModContent.NPCType<BlackGoop>();
                var transfurWhiteGoop = playerTransfur.npcType == ModContent.NPCType<WhiteGoop>();
                var transfurBlackCub = playerTransfur.npcType == ModContent.NPCType<DarkLatexCub>();
                var transfurWhiteCub = playerTransfur.npcType == ModContent.NPCType<WhiteLatexCub>();
                var transfurBlackLatex = playerTransfur.npcType == ModContent.NPCType<MaleDarkLatex>();
                var transfurWhiteLatex = playerTransfur.npcType == ModContent.NPCType<WhiteKnight>();

                if (transfurBlackGoop)
                {
                    AddIf(true, "TransfurGoop", string.Empty);
                    AddIf(true, "TransfurBlackGoop", string.Empty);
                }
                else if (transfurWhiteGoop)
                {
                    AddIf(true, "TransfurGoop", string.Empty);
                    AddIf(true, "TransfurWhiteGoop", string.Empty);
                }
                else if (transfurBlackCub)
                {
                    AddIf(true, "TransfurCub", string.Empty);
                    AddIf(true, "TransfurBlackCub", string.Empty);
                }
                else if (transfurWhiteCub)
                {
                    AddIf(true, "TransfurCub", string.Empty);
                    AddIf(true, "TransfurWhiteCub", string.Empty);
                }
                else if (transfurBlackLatex)
                    AddIf(true, "TransfurBlackLatex");
                else if (transfurWhiteLatex)
                    AddIf(true, "TransfurWhiteLatex");
            }
        }

        public static void AddNPCIdentifiers()
        {
            var npcIdentifiers = ModSupportSystem.NPCIdentifiers;

            // Check which NPCs on the list are present and add keywords for them
            var npcIDs = npcIdentifiers.Keys.ToList();
            foreach (var npcID in npcIDs)
            {
                var npcIndex = NPC.FindFirstNPC(npcID);
                if (npcIndex != -1)
                {
                    var npcIdentifier = npcIdentifiers[npcID];
                    var tmpNPC = Main.npc[npcIndex];
                    AddIf(true, $"Name{npcIdentifier}", tmpNPC.GivenName);
                    AddIf(true, $"{npcIdentifier}Present", string.Empty);
                }
            }
        }

        public static void AddNearbyObjects(NPC npc)
        {
            if (npc != null)
            {
                var pos = npc.Center.ToTileCoordinates();
                var nearestPaintingName = ChangedUtils.GetNearestPaintingName(pos.X, pos.Y);

                if (nearestPaintingName != null)
                    AddIf(true, $"NearPainting{nearestPaintingName}", string.Empty);
            }
        }
    }
}
