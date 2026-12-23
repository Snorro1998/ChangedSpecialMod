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

                AddNPCIdentifiers();

                foreach (var mod in ModSupportSystem.externalMods)
                {
                    if (mod == null)
                        continue;

                    mod.AddChatKeywords();
                }

                AddDownedBosses();
                AddGames();

                // You can't date Town NPCs, but they have some extra dialogue
                AddIf(ModSupportSystem.IsModActive(ModTitles.DateMod), "TDateMod", string.Empty);
                // Dr K can talk about the underground lab (TeoChrome)
                AddIf(ModSupportSystem.IsModActive(ModTitles.Redemption), "ModRedemption", string.Empty);

                AddNearbyObjects(npc);

                var player = Main.LocalPlayer;
                if (player != null)
                {
                    // Check if playing with any race from MrPlagues mod, or a race mod dependant from it.
                    // If so, call the player by the race name, instead of 'human'
                    var raceName = GetMrPlaguesRaceDisplayName(player);
                    if (raceName == null)
                        raceName = Language.GetTextValue("Mods.ChangedSpecialMod.Races.Other.Human");
                    AddIf(true, "PlayerRace", raceName);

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

        public static void AddGames()
        {
            if (GameSupportSystem.games != null && GameSupportSystem.games.Count > 0)
            {
                var gamesFactory = new List<string>();
                var gamesFarming = new List<string>();
                var gamesHorror = new List<string>();
                var gamesParty = new List<string>();

                var namesFactory = new List<string>()
                {
                    "Factorio",
                    "Satisfactory"
                };

                var namesFarming = new List<string>()
                {
                    "Farming Simulator",
                    "Fields of Mistria",
                    "Stardew Valley"
                };

                var namesHorror = new List<string>()
                {
                    "Slender Man",
                    "Five Nights at Freddy's",
                    "Hello Neighbor",
                    "Poppy Playtime",
                    "Garten of Banban"
                };

                var namesParty = new List<string>()
                {
                    "Jackbox",
                    "Among Us"
                };

                foreach (var game in GameSupportSystem.games)
                {
                    if (namesFactory.Contains(game))
                        gamesFactory.Add(game);
                    else if (namesFarming.Contains(game))
                        gamesFarming.Add(game);
                    else if (namesHorror.Contains(game))
                        gamesHorror.Add(game);
                    else if (namesParty.Contains(game))
                        gamesParty.Add(game);

                    var gameName = StringUtils.GetAlphaNumeric(game);
                    AddIf(true, $"HasGame{gameName}");
                }

                if (gamesFactory.Count > 0)
                    AddIf(true, $"GameNameFactory", Utils.SelectRandom(Main.rand, gamesFactory.Distinct().ToArray()));
                if (gamesFarming.Count > 0)
                    AddIf(true, $"GameNameFarming", Utils.SelectRandom(Main.rand, gamesFarming.Distinct().ToArray()));
                if (gamesHorror.Count > 0)
                    AddIf(true, $"GameNameHorror", Utils.SelectRandom(Main.rand, gamesFarming.Distinct().ToArray()));
                if (gamesParty.Count > 0)
                    AddIf(true, $"GameNameParty", Utils.SelectRandom(Main.rand, gamesParty.Distinct().ToArray()));
            }
        }

        public static string GetMrPlaguesRaceDisplayName(Player player)
        {
            var modMrPlagueRaces = ModSupportSystem.modMrPlagueRaces;

            if (modMrPlagueRaces == null)
                return null;

            try
            {
                Type modPlayerType = ModSupportSystem.modMrPlagueRaces.Code.GetType("MrPlagueRaces.MrPlagueRacesPlayer");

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
