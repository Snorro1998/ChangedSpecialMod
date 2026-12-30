using ChangedSpecialMod.Common.Configs;
using ChangedSpecialMod.Common.Systems;
using ChangedSpecialMod.Content.Biomes;
using ChangedSpecialMod.Content.Dusts;
using ChangedSpecialMod.Content.Items.Ammo;
using ChangedSpecialMod.Content.Items.Debug;
using ChangedSpecialMod.Content.Items.Rockets;
using ChangedSpecialMod.Content.Items.Syringes;
using ChangedSpecialMod.Content.NPCs.AIStyles;
using ChangedSpecialMod.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Events;
using Terraria.GameContent.ItemDropRules;
using Terraria.GameContent.Personalities;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;


namespace ChangedSpecialMod.Content.NPCs
{
    public class ShopData
    {
        public string InternalName;
        public string DisplayKey;

        public ShopData(string internalName, string displayKey)
        {
            InternalName = internalName;
            DisplayKey = displayKey;
        }
    }

    [AutoloadHead]
    public class Scientist : ModNPC
    {
        private static int shopIndex = 0;
        private const string ShopNamePath = "Mods.ChangedSpecialMod.ShopNames";

        private static readonly List<ShopData> Shops = new()
        {
            new ShopData("First Shop", "Furniture"),
            new ShopData("Second Shop", "Potions"),
            new ShopData("Third Shop", "BossSummons"),
            new ShopData("Fourth Shop", "Solutions"),
            new ShopData("Fifth Shop", "Syringes"),
            new ShopData("Sixth Shop", "Fireworks"),
            new ShopData("Seventh Shop", "DebugItems"),
        };

        //private static int ShimmerHeadIndex;
        private static Profiles.StackedNPCProfile NPCProfile;
        private DialogueObject dialogueCurrent = null;

        // This should add up to 1 or it will break (so don't use something like 0.3)
        public float animationSpeed = 1.0f;

        public static DialogueObject DialogueNormal;
        public static DialogueObject DialoguePirates;
        public static DialogueObject DialogueMartians;
        public static DialogueObject DialogueBloodMoon;
        public static DialogueObject DialogueEclipse;
        public static DialogueObject DialogueParty;

        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 25;
            NPCID.Sets.ExtraFramesCount[Type] = 9;
            NPCID.Sets.AttackFrameCount[Type] = 4;

            NPCID.Sets.DangerDetectRange[Type] = 700;
            NPCID.Sets.AttackType[Type] = 0;
            NPCID.Sets.AttackTime[Type] = 34;
            NPCID.Sets.AttackAverageChance[Type] = 30;

            NPCID.Sets.NPCBestiaryDrawModifiers drawModifiers = new NPCID.Sets.NPCBestiaryDrawModifiers()
            {
                Velocity = 1f
            };

            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawModifiers);

            NPC.Happiness
                .SetBiomeAffection<WhiteLatexSurfaceBiome>(AffectionLevel.Love)
                .SetBiomeAffection<WhiteLatexSurfaceJungleBiome>(AffectionLevel.Love)
                .SetBiomeAffection<WhiteLatexSurfaceDesertBiome>(AffectionLevel.Love)
                .SetBiomeAffection<WhiteLatexSurfaceSnowBiome>(AffectionLevel.Love)

                .SetBiomeAffection<OceanBiome>(AffectionLevel.Like)

                .SetBiomeAffection<BlackLatexSurfaceBiome>(AffectionLevel.Dislike)
                .SetBiomeAffection<BlackLatexSurfaceJungleBiome>(AffectionLevel.Dislike)
                .SetBiomeAffection<BlackLatexSurfaceDesertBiome>(AffectionLevel.Dislike)
                .SetBiomeAffection<BlackLatexSurfaceSnowBiome>(AffectionLevel.Dislike)

                .SetNPCAffection(NPCID.Nurse, AffectionLevel.Love)
                .SetNPCAffection(NPCID.BestiaryGirl, AffectionLevel.Like)
                .SetNPCAffection(NPCID.Wizard, AffectionLevel.Dislike)
                .SetNPCAffection(NPCID.ArmsDealer, AffectionLevel.Hate);

            //ContentSamples.NpcBestiaryRarityStars[Type] = 3; // We can override the default bestiary star count calculation by setting this.
        }

        public override int? PickEmote(Player closestPlayer, List<int> emoteList, WorldUIAnchor otherAnchor)
        {
            var changedNPC = NPC.Changed();
            emoteList = changedNPC.GetEmoteList(NPC, closestPlayer, emoteList, otherAnchor);
            var index = ChangedUtils.MainRandNext(0, emoteList.Count);
            return emoteList[index];
        }

        public override bool UsesPartyHat()
        {
            return false;
        }

        public override void SetDefaults()
        {
            NPC.townNPC = true;
            NPC.friendly = true;
            NPC.width = 18;
            NPC.height = 40;
            NPC.aiStyle = NPCAIStyleID.Passive;
            NPC.damage = 25;
            NPC.defense = 15;
            NPC.lifeMax = 400;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0.5f;
            AnimationType = NPCID.Guide;
            SpawnModBiomes = new int[] { ModContent.GetInstance<WhiteLatexSurfaceBiome>().Type };

            var changedNPC = NPC.Changed();
            changedNPC.DefaultHitEffect = true;
            changedNPC.GooType = GooType.White;
            changedNPC.CanHaveBeer = true;
            changedNPC.HatXOffset = 0;
            changedNPC.HatYOffset = -48;
            changedNPC.BeerXOffset = -6;
            changedNPC.BeerYOffset = -3;

            InitDialogue();
        }

        private void InitDialogue()
        {
            DialogueNormal = new DialogueObject("DrK", "Normal");
            DialogueNormal.Append("DrK", "NPCs");
            DialogueNormal.Append("DrK", "Weather");
            DialogueNormal.Append("DrK", "NearPainting");

            DialogueNormal.Append("DrK", "Valentine");
            //DialogueNormal.Append("Puro", "Easter");
            DialogueNormal.Append("DrK", "Oktoberfest");
            DialogueNormal.Append("DrK", "Halloween");
            DialogueNormal.Append("DrK", "Xmas");

            DialogueNormal.AppendFromExternalMods("DrK");

            DialoguePirates = new DialogueObject("DrK", "Pirates");
            DialogueMartians = new DialogueObject("DrK", "Martians");
            DialogueBloodMoon = new DialogueObject("DrK", "BloodMoon");
            DialogueEclipse = new DialogueObject("DrK", "Eclipse");
            DialogueParty = new DialogueObject("DrK", "Party");
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.ChangedSpecialMod.NPCs.Scientist.Description"))
            });
        }
        public override bool CanTownNPCSpawn(int numTownNPCs)
        {
            return DownedBossSystem.DownedBehemoth || DownedBossSystem.DownedCrystalDragon;
        }

        public override ITownNPCProfile TownNPCProfile()
        {
            return NPCProfile;
        }

        public override List<string> SetNPCNameList()
        {
            return new List<string>()
            {
                "Dr. K"
            };
        }

        public override string GetChat()
        {
            var changedNPC = NPC.Changed();
            var keyWords = changedNPC.GetChatKeyWords(NPC);
            var invasionType = Main.invasionType;
            var eclipse = Main.eclipse;
            var bloodMoon = Main.bloodMoon;
            dialogueCurrent = DialogueNormal;

            switch (invasionType)
            {
                case InvasionID.PirateInvasion:
                    dialogueCurrent = DialoguePirates;
                    break;
                case InvasionID.MartianMadness:
                    dialogueCurrent = DialogueMartians;
                    break;
                default:
                    if (BirthdayParty.PartyIsUp)
                    {
                        dialogueCurrent = DialogueParty;
                    }
                    else if (Main.bloodMoon)
                    {
                        dialogueCurrent = DialogueBloodMoon;
                    }
                    else if (Main.eclipse)
                    {
                        dialogueCurrent = DialogueEclipse;
                    }
                    break;
            }

            (string dialogueText, string emotionText) = dialogueCurrent.GetDialogue(keyWords);
            NPCPortraitSystem.UpdatePortrait(ModContent.NPCType<Scientist>(), emotionText);

            // Something funni if you use Dutch language
            //if (dialogueText.ToLower().Contains("feestje van keesje"))
            //    SoundEngine.PlaySound(Sounds.SoundFeestjeVanKeesje, Main.LocalPlayer.Center);

            return dialogueText;
        }

        public override void SetChatButtons(ref string button, ref string button2)
        {
            var config = NPCConfig.Instance;
            button2 = Language.GetTextValue($"{ShopNamePath}.CycleShop");

            var fireworks = BirthdayParty.PartyIsUp || config.SellFireworks;
            var debugItems = config.SellDebugItems;
            if (shopIndex == 5 && !fireworks)
                shopIndex++;

            if (shopIndex == 6 && !debugItems)
                shopIndex++;

            if (shopIndex >= Shops.Count)
                shopIndex = 0;

            var currentShop = Shops[shopIndex];
            button = Language.GetTextValue($"{ShopNamePath}.{currentShop.DisplayKey}");
        }

        public override void OnChatButtonClicked(bool firstButton, ref string shop)
        {
            // Open shop button
            if (firstButton)
            {
                shop = Shops[shopIndex].InternalName;
            }
            // Cycle shops
            else
            {
                var config = NPCConfig.Instance;
                var fireworks = BirthdayParty.PartyIsUp || config.SellFireworks;
                var debugItems = config.SellDebugItems;

                shopIndex++;

                if (shopIndex == 5 && !fireworks)
                    shopIndex++;

                if (shopIndex == 6 && !debugItems)
                    shopIndex++;

                if (shopIndex >= Shops.Count)
                    shopIndex = 0;
            }
        }

        public override void AddShops()
        {
            new NPCShop(Type, Shops[0].InternalName)
                .Add<Items.Placeable.LabTileBlock>()
                .Add<Items.Placeable.CautionTileBlock>()
                .Add<Items.Placeable.Furniture.LabDoor>()
                .Add<Items.Placeable.Furniture.Elevator>()
                .Add<Items.Placeable.Furniture.LabTable>()
                .Add<Items.Placeable.Furniture.IrisScanner>()
                .Add<Items.Placeable.Furniture.Fan>()
                .Add<Items.Placeable.Furniture.Locker>()
                .Add<Items.Placeable.Furniture.Generator>()
                .Add<Items.Placeable.Furniture.Cryopod>()
                .Add<Items.Placeable.Furniture.GreenOfficeChair>()
                .Add<Items.Placeable.Furniture.RedOfficeChair>()
                .Add<Items.Placeable.Furniture.BlueOfficeChair>()
                .Register();

            new NPCShop(Type, Shops[1].InternalName)
                .Add(ItemID.Bottle)
                .Add(ItemID.LesserHealingPotion)
                .Add(ItemID.LesserManaPotion)
                //.Add(ItemID.RegenerationPotion) this one is OP
                .Add(ItemID.ArcheryPotion)
                .Add(ItemID.InvisibilityPotion)
                .Add(ItemID.ShinePotion)
                .Add(ItemID.NightOwlPotion)
                .Add(ItemID.FlipperPotion)
                .Add(ItemID.IronskinPotion)
                .Register();

            new NPCShop(Type, Shops[2].InternalName)
                .Add<Items.Summons.SummonWhiteTail>()
                .Add<Items.Summons.SummonWolfKing>()
                .Add<Items.Summons.SummonBehemoth>()
                .Add<Items.Summons.SummonCrystalDragon>()
                .Register();

            new NPCShop(Type, Shops[3].InternalName)
                .Add<BlackLatexSolution>()
                .Add<WhiteLatexSolution>()
                .Add<DryDirtSolution>()
                .Register();

            new NPCShop(Type, Shops[4].InternalName)
                .Add<Syringe>()
                .Add<BlackSyringe>()
                .Add<WhiteSyringe>()
                .Register();

            new NPCShop(Type, Shops[5].InternalName)
                .Add(ItemID.RedRocket)
                .Add(ItemID.GreenRocket)
                .Add(ItemID.BlueRocket)
                .Add<RocketGuide>()
                .Add<RocketEyeOfCthulu>()
                .Add<RocketEaterOfWorlds>()
                .Add<RocketSkeletron>()
                .Add<RocketWhiteTail>()
                .Add<RocketPuro>()
                .Add<RocketPrototype>()
                .Register();

            new NPCShop(Type, Shops[6].InternalName)
                .Add<DebugTeleportToLatex>()
                .Add<DebugSpawnAllNPCs>()
                .Add<DebugSpawnAllBosses>()
                .Add<DebugResetBosses>()
                .Add<DebugSpawnColin>()
                //.Add<SummonShark>()
                //.Add<SummonExperiment009>()
                .Register();
        }

        /// <summary>
        /// Change the health and mana potions sold depending on progression
        /// </summary>
        /// <param name="shopName"></param>
        /// <param name="items"></param>
		public override void ModifyActiveShop(string shopName, Item[] items)
        {
            var downedEye = NPC.downedBoss1;
            var downedWorm = NPC.downedBoss2;
            var downedSkeletron = NPC.downedBoss3;

            var guidePresent = NPC.AnyNPCs(NPCID.Guide);
            var puroPresent = NPC.AnyNPCs(ModContent.NPCType<Puro>());
            var prototypePresent = NPC.AnyNPCs(ModContent.NPCType<Prototype>());

            // Potions
            if (shopName.Contains("Second Shop"))
            {
                var healthPotion = ItemID.LesserHealingPotion;
                var manaPotion = ItemID.LesserManaPotion;
                var hardMode = Main.hardMode;
                var killedAllMechs = NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3;
                var killedMoonLord = NPC.downedMoonlord;

                if (hardMode)
                {
                    if (killedMoonLord)
                    {
                        healthPotion = ItemID.SuperHealingPotion;
                        manaPotion = ItemID.SuperManaPotion;
                    }
                    else if (killedAllMechs)
                    {
                        healthPotion = ItemID.GreaterHealingPotion;
                        manaPotion = ItemID.GreaterManaPotion;
                    }
                    else
                    {
                        healthPotion = ItemID.HealingPotion;
                        manaPotion = ItemID.ManaPotion;
                    }
                }

                if (healthPotion != ItemID.LesserHealingPotion)
                {
                    foreach (Item item in items)
                    {
                        // Skip 'air' items and null items.
                        if (item == null || item.type == ItemID.None)
                        {
                            continue;
                        }

                        if (item.type == ItemID.LesserHealingPotion)
                        {
                            item.type = healthPotion;
                        }
                        else if (item.type == ItemID.LesserManaPotion)
                        {
                            item.type = manaPotion;
                        }
                    }
                }
            }

            // Fireworks
            else if (shopName.Contains("Sixth Shop"))
            {
                // Clear the shop
                for (int i = 0; i < items.Length; i++)
                    items[i] = null;

                var itemList = new List<int>()
                {
                    ItemID.RedRocket,
                    ItemID.GreenRocket,
                    ItemID.BlueRocket,
                };

                if (guidePresent)
                    itemList.Add(ModContent.ItemType<RocketGuide>());
                if (downedEye)
                    itemList.Add(ModContent.ItemType<RocketEyeOfCthulu>());
                if (downedWorm)
                    itemList.Add(ModContent.ItemType<RocketEaterOfWorlds>());
                if (downedSkeletron)
                    itemList.Add(ModContent.ItemType<RocketSkeletron>());
                
                if (puroPresent)
                    itemList.Add(ModContent.ItemType<RocketPuro>());
                if (prototypePresent)
                    itemList.Add(ModContent.ItemType<RocketPrototype>());
                if (DownedBossSystem.DownedWhiteTail)
                    itemList.Add(ModContent.ItemType<RocketWhiteTail>());

                for (int i = 0; i < itemList.Count; i++)
                {
                    if (i >= items.Length)
                        break;

                    items[i] = new Item(itemList[i]);
                }
            }
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ItemID.HealingPotion));
        }

        public override bool CanGoToStatue(bool toKingStatue)
        {
            return toKingStatue;
        }

        // Create a square of pixels around the NPC on teleport.
        public void StatueTeleport()
        {
            for (int i = 0; i < 30; i++)
            {
                Vector2 position = Main.rand.NextVector2Square(-20, 21);
                if (Math.Abs(position.X) > Math.Abs(position.Y))
                {
                    position.X = Math.Sign(position.X) * 20;
                }
                else
                {
                    position.Y = Math.Sign(position.Y) * 20;
                }

                Dust.NewDustPerfect(NPC.Center + position, ModContent.DustType<Sparkle>(), Vector2.Zero).noGravity = true;
            }
        }

        public override void TownNPCAttackStrength(ref int damage, ref float knockback)
        {
            damage = NPC.damage;
            knockback = 4f;
        }

        public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
        {
            cooldown = 30;
            randExtraCooldown = 30;
        }

        public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
        {
            projType = ProjectileID.NurseSyringeHurt;
            attackDelay = 20;
        }

        public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
        {
            multiplier = 12f;
            randomOffset = 2f;
        }

        private void UpdateHatPosition(int frameHeight)
        {
            var changedNPC = NPC.Changed();
            var frame = NPC.frame;
            var fr = frame.Top / frameHeight;
            var hatXOffset = 0;
            var hatYOffset = -46;

            // Walking
            if (fr == 1 || fr == 7 || fr == 8 || fr == 15)
            {
                hatYOffset += 2;
            }
            // Walking (18 = sitting)
            else if (fr == 4 || fr == 5 || fr == 11 || fr == 12 || fr == 18)
            {
                hatYOffset -= 2;
            }
            // Attack frame 1
            else if (fr == 21)
            {
                hatXOffset += 2;
                hatYOffset -= 2;
            }
            // Attack frame 4
            else if (fr == 24)
            {
                hatXOffset -= 2;
                hatYOffset += 2;
            }

            changedNPC.HatYOffset = hatYOffset;
        }

        private void DetermineHat(ChangedNPC changedNPC)
        {
            var hatId = -1;
            string modHat = null;
            changedNPC.HasBeer = false;

            if (BirthdayParty.PartyIsUp)
            {
                hatId = ItemID.PartyHat;
            }
            else if (Main.invasionType == InvasionID.PirateInvasion)
            {
                hatId = ItemID.BuccaneerBandana;
            }
            else if (ChangedSpecialModClientConfig.Instance.Holidays)
            {
                switch (SeasonSystem.season)
                {
                    case SeasonalEvent.Birthday:
                        hatId = ItemID.PartyHat;
                        break;
                    case SeasonalEvent.Valentine:
                        hatId = ItemID.TopHat;
                        break;
                    case SeasonalEvent.Fiesta:
                        modHat = "Content/Items/SombreroHat";
                        break;
                    case SeasonalEvent.Oktoberfest:
                        changedNPC.HasBeer = true;
                        modHat = "Content/Items/AlpineHat";
                        break;
                    case SeasonalEvent.Halloween:
                        hatId = ItemID.GhostMask;
                        break;
                    case SeasonalEvent.XMas:
                        hatId = ItemID.TreeMask;
                        break;
                }
            }

            if (hatId != -1 || modHat != null)
            {
                if (modHat != null)
                    changedNPC.SetHat(modHat);
                else
                    changedNPC.SetHat(hatId);
            }
            else
            {
                changedNPC.RemoveHat();
            }
        }

        public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
        {
            var changedNPC = NPC.Changed();
            DetermineHat(changedNPC);
            changedNPC.PostDrawExtra(NPC, spriteBatch, screenPos, drawColor);
            base.PostDraw(spriteBatch, screenPos, drawColor);
        }

        public override bool PreAI()
        {
            AIPassive.Update(NPC);
            return false;
        }

        public override void FindFrame(int frameHeight)
        {
            base.FindFrame(frameHeight);
            UpdateHatPosition(frameHeight);
        }
    }
}