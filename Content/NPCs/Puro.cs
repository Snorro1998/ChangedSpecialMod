using ChangedSpecialMod.Common.Configs;
using ChangedSpecialMod.Common.Systems;
using ChangedSpecialMod.Content.Biomes;
using ChangedSpecialMod.Content.Dusts;
using ChangedSpecialMod.Content.Items;
using ChangedSpecialMod.Content.Items.Food;
using ChangedSpecialMod.Content.Projectiles;
using ChangedSpecialMod.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.DataStructures;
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
    public class QuestReward
    {
        public int id = 0;
        public int stack = 1;
        public float chance = 1;

        public QuestReward(int ID, int stack, float chance)
        {
            id = ID;
            this.stack = stack;
            this.chance = chance;
        }
    }

	[AutoloadHead]
	public partial class Puro : ModNPC
	{
        private static int shopIndex = 0;
        private const string ShopNamePath = "Mods.ChangedSpecialMod.ShopNames";

        private int loveNPC = NPCID.BestiaryGirl;
        private int likeNPC = NPCID.PartyGirl;
        private int dislikeNPC = NPCID.TaxCollector;
        private int hateNPC = NPCID.Angler;

        private HappinessObject happinessOld = null;

        private static readonly List<ShopData> Shops = new()
        {
            new ShopData("First Shop", "Shop"),
            new ShopData("Second Shop", "Paintings"),
            new ShopData("Third Shop", "Pictures"),
            new ShopData("Fourth Shop", "Books"),
        };

		//private static int ShimmerHeadIndex;
		private static Profiles.StackedNPCProfile NPCProfile;
        private DialogueObject dialogueCurrent = null;

        // This should add up to 1 or it will break (so don't use something like 0.3)
        public float animationSpeed = 1.0f;

        public bool questBookButtonVisible = false;

        public static DialogueObject DialogueNormal = new DialogueObject("Puro", "Normal");
        public static DialogueObject DialoguePirates = new DialogueObject("Puro", "Pirates");
        public static DialogueObject DialogueMartians = new DialogueObject("Puro", "Martians");
        public static DialogueObject DialogueBloodMoon = new DialogueObject("Puro", "BloodMoon");
        public static DialogueObject DialogueEclipse = new DialogueObject("Puro", "Eclipse");
        public static DialogueObject DialogueParty = new DialogueObject("Puro", "Party");

        public override void SetStaticDefaults() 
		{
			Main.npcFrameCount[Type] = 44;
			NPCID.Sets.ExtraFramesCount[Type] = 28;
			NPCID.Sets.AttackFrameCount[Type] = 4;
			NPCID.Sets.DangerDetectRange[Type] = 700;
			NPCID.Sets.AttackType[Type] = 0;
			NPCID.Sets.AttackTime[Type] = 90;
			NPCID.Sets.AttackAverageChance[Type] = 30;

			NPCID.Sets.NPCBestiaryDrawModifiers drawModifiers = new NPCID.Sets.NPCBestiaryDrawModifiers() 
			{
				Velocity = 1f
			};

			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawModifiers);

			NPC.Happiness

                .SetBiomeAffection<BlackLatexSurfaceBiome>(AffectionLevel.Love)
                .SetBiomeAffection<BlackLatexSurfaceJungleBiome>(AffectionLevel.Love)
                .SetBiomeAffection<BlackLatexSurfaceDesertBiome>(AffectionLevel.Love)
                .SetBiomeAffection<BlackLatexSurfaceSnowBiome>(AffectionLevel.Love)

                .SetBiomeAffection<ForestBiome>(AffectionLevel.Like)

                .SetBiomeAffection<WhiteLatexSurfaceBiome>(AffectionLevel.Dislike)
                .SetBiomeAffection<WhiteLatexSurfaceJungleBiome>(AffectionLevel.Dislike)
                .SetBiomeAffection<WhiteLatexSurfaceDesertBiome>(AffectionLevel.Dislike)
                .SetBiomeAffection<WhiteLatexSurfaceSnowBiome>(AffectionLevel.Dislike)
				
				.SetNPCAffection(loveNPC, AffectionLevel.Love) 
				.SetNPCAffection(likeNPC, AffectionLevel.Like) 
				.SetNPCAffection(dislikeNPC, AffectionLevel.Dislike)
				.SetNPCAffection(hateNPC, AffectionLevel.Hate); 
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
            AnimationType = NPCID.None;
            SpawnModBiomes = new int[] { ModContent.GetInstance<BlackLatexSurfaceBiome>().Type };

            var changedNPC = NPC.Changed();
            changedNPC.DefaultHitEffect = true;
            changedNPC.GooType = GooType.Black;
            changedNPC.CanHaveBeer = true;
            InitDialogue();
        }

        private void InitDialogue()
        {
            DialogueNormal = new DialogueObject("Puro", "Normal");
            DialogueNormal.Append("Puro", "NPCs");
            DialogueNormal.Append("Puro", "Weather");
            DialogueNormal.Append("Puro", "Books");
            DialogueNormal.Append("Puro", "Oranges");
            DialogueNormal.Append("Puro", "NearPainting");
            
            DialogueNormal.Append("Puro", "Valentine");
            //DialogueNormal.Append("Puro", "Easter");
            DialogueNormal.Append("Puro", "Oktoberfest");
            DialogueNormal.Append("Puro", "Halloween");
            DialogueNormal.Append("Puro", "Xmas");
            
            DialogueNormal.AppendFromExternalMods("Puro");

            DialoguePirates = new DialogueObject("Puro", "Pirates");
            DialogueMartians = new DialogueObject("Puro", "Martians");
            DialogueBloodMoon = new DialogueObject("Puro", "BloodMoon");
            DialogueEclipse = new DialogueObject("Puro", "Eclipse");
            DialogueParty = new DialogueObject("Puro", "Party");
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.ChangedSpecialMod.NPCs.Puro.Description"))
            });
        }

		public override bool CanTownNPCSpawn(int numTownNPCs) 
		{
			return DownedBossSystem.DownedWhiteTail || DownedBossSystem.DownedWolfKing || DownedBossSystem.DownedBehemoth || DownedBossSystem.DownedCrystalDragon;
		}

        public override ITownNPCProfile TownNPCProfile() 
        {
			return NPCProfile;
		}

		public override List<string> SetNPCNameList() 
        {
			return new List<string>() 
            {
				"Puro"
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
                    // He also wears a partyhat on the birthday season, but doesnt use the dialogue there
					if (BirthdayParty.PartyIsUp)
                        dialogueCurrent = DialogueParty;
                    else if (Main.bloodMoon)
                        dialogueCurrent = DialogueBloodMoon;
                    else if (Main.eclipse)
                        dialogueCurrent = DialogueEclipse;
                    break;
            }

            (string dialogueText, string emotionText) = dialogueCurrent.GetDialogue(keyWords);
            NPCPortraitSystem.UpdatePortrait(ModContent.NPCType<Puro>(), emotionText);
            return dialogueText;
		}

        public override void SetChatButtons(ref string button, ref string button2)
        {
            button2 = Language.GetTextValue($"{ShopNamePath}.CycleShop");
            var currentShop = Shops[shopIndex];
            button = Language.GetTextValue($"{ShopNamePath}.{currentShop.DisplayKey}");
            questBookButtonVisible = currentShop.DisplayKey == "Books";
            UpdatePortraitOnHappinessButtonClicked();
        }

        // This is awful, because it is run every frame
        // happinessOld is used for caching so at least the texture won't be updated every time
        private void UpdatePortraitOnHappinessButtonClicked()
        {
            var happiness = new HappinessObject(
                NPC, "Puro", 
                NPCID.Angler, NPCID.TaxCollector, NPCID.PartyGirl, NPCID.BestiaryGirl, 
                "Desert", null, "Forest", "Mods.ChangedSpecialMod.BlackLatexSurfaceBiome.TownNPCDialogueName");
            // This will only be true if the happiness dialogue is open
            if (happiness.ContainsAny)
            {                
                if (happinessOld == null)
                {
                    happinessOld = happiness;
                    var emotion = happiness.GetEmotion();
                    NPCPortraitSystem.UpdatePortrait(ModContent.NPCType<Puro>(), emotion);
                }
            }
            else
            {
                happinessOld = null;
            }
        }

        private List<QuestReward> GetRandomRewards()
        {
            var rewards = new List<QuestReward>();
            var possibleRewards = new List<QuestReward>();

            possibleRewards.Add(new QuestReward(ItemID.LifeCrystal, 1, 0.2f));

            // crates
            possibleRewards.Add(new QuestReward(ItemID.WoodenCrate, 1, 0.6f));
            possibleRewards.Add(new QuestReward(ItemID.IronCrate, 1, 0.3f));

            // food
            var foodID = ChangedUtils.Choose(
                ItemID.Apple,
                ItemID.Lemon,
                ModContent.ItemType<Orange>(), 
                ItemID.Coconut);
            possibleRewards.Add(new QuestReward(foodID, 3, 0.6f));

            // potions
            var potionIDs = new List<int>
            {
                ItemID.ArcheryPotion,
                ItemID.BattlePotion,
                ItemID.CalmingPotion,
                ItemID.CratePotion
            };

            foreach (var potionID in potionIDs)
            {
                possibleRewards.Add(new QuestReward(potionID, 3, 0.2f));
            }

            foreach (var possibleReward in possibleRewards)
            {
                if (Main.rand.NextFloat() <= possibleReward.chance)
                {
                    rewards.Add(possibleReward);
                }
            }

            if (rewards.Count == 0)
            {
                var maxChance = possibleRewards.OrderByDescending(x => x.chance).First().chance;
                foreach (var possibleReward in possibleRewards)
                {
                    if (Main.rand.NextFloat() * maxChance <= possibleReward.chance)
                    {
                        rewards.Add(possibleReward);
                    }
                }
            }

            return rewards;
        }

        private void QuestBookLogic()
        {
            var player = Main.LocalPlayer;
            var index = -1;

            for (int i = 0; i < player.inventory.Length; i++)
            {
                var item = player.inventory[i];
                if (item != null && item.type == ModContent.ItemType<QuestBook>())
                {
                    index = i;
                    break;
                }
            }

            var chatText = ChangedUtils.Choose("NoBook1", "NoBook2");

            if (index != -1)
            {
                player.inventory[index].SetDefaults(ItemID.None, false);
                chatText = ChangedUtils.Choose("GiveBook1", "GiveBook2");
                var rewards = GetRandomRewards();
                if (rewards.Any())
                {
                    foreach (var reward in rewards)
                    {
                        player.QuickSpawnItem(new EntitySource_Gift(NPC), reward.id, reward.stack);
                    }
                }
            }

            var changedNPC = NPC.Changed();
            var keywords = changedNPC.GetChatKeyWords(NPC);
            var playerRace = keywords.ContainsValue("PlayerRace") ? keywords["PlayerRace"] : "human";

            var txt = Language.GetTextValue($"Mods.ChangedSpecialMod.NPCs.Dialogue.Puro.QuestBook.{chatText}");
            txt = txt.Replace("{PlayerRace}", playerRace);
            Main.npcChatText = txt;
        }

        public override void OnChatButtonClicked(bool firstButton, ref string shop)
        {
            if (firstButton)
            {
                if (questBookButtonVisible)
                    QuestBookLogic();
                else
                    shop = Shops[shopIndex].InternalName;
            }
            else
                shopIndex = (shopIndex + 1) % Shops.Count;
        }

        public override void AddShops() 
        {
			new NPCShop(Type, Shops[0].InternalName)
                .Add<Items.BlackGoo>()
                .Add<Items.WhiteGoo>()
                .Add(ItemID.Book)
                .Add<Items.Weapons.Encyclopedia>()
                .Add<Items.Calendar>()
				.Add<Items.Placeable.Furniture.PackingBox>()
				.Add<Items.Placeable.Furniture.DocumentPaper>()
				.Add<Items.Placeable.Furniture.StorageBox>()
				.Add<Items.Placeable.Furniture.StackOfBoxes>()
				.Add<Items.Placeable.Furniture.CelebrationCake>()
				.Add<Items.Placeable.Furniture.PuroPlush>()
				.Add<Items.Placeable.Furniture.SharkPlush>()
				.Add<Items.Placeable.Furniture.FennecPlush>()
				.Add<Items.Placeable.Furniture.Basketball>()
				.Add<Items.Placeable.Furniture.Blocks>()
                .Register();

			new NPCShop(Type, Shops[1].InternalName)
                // Normal paintings
                .Add<Items.Placeable.Furniture.Painting1>()
                .Add<Items.Placeable.Furniture.Painting2>()
                .Add<Items.Placeable.Furniture.Painting3>()
                .Add<Items.Placeable.Furniture.Painting4>()
                .Add<Items.Placeable.Furniture.Painting5>()
                .Add<Items.Placeable.Furniture.Painting8>()
                .Add<Items.Placeable.Furniture.Painting9>()
                .Add<Items.Placeable.Furniture.Painting10>()
                .Add<Items.Placeable.Furniture.Painting11>()
                .Add<Items.Placeable.Furniture.Painting16>()
                .Add<Items.Placeable.Furniture.Painting17>()
                .Add<Items.Placeable.Furniture.Painting18>()
                .Add<Items.Placeable.Furniture.Painting19>()
                .Add<Items.Placeable.Furniture.Painting20>()
                .Add<Items.Placeable.Furniture.Painting21>()

                // Big paintings
                .Add<Items.Placeable.Furniture.Painting6>()
                .Add<Items.Placeable.Furniture.Painting7>()
                .Add<Items.Placeable.Furniture.Painting12>()
                .Add<Items.Placeable.Furniture.Painting13>()
                .Add<Items.Placeable.Furniture.Painting14>()
                .Add<Items.Placeable.Furniture.Painting15>()

                // Drunk paintings
                .Add<Items.Placeable.Furniture.DrunkPainting1>()
                .Add<Items.Placeable.Furniture.DrunkPainting2>()
                .Add<Items.Placeable.Furniture.DrunkPainting3>()
                .Add<Items.Placeable.Furniture.DrunkPainting4>()
                .Add<Items.Placeable.Furniture.DrunkPainting5>()
                .Add<Items.Placeable.Furniture.DrunkPainting6>()
                .Register();

            new NPCShop(Type, Shops[2].InternalName)
                // Pictures
                .Add<Items.Placeable.Furniture.Pictures1>()
                .Add<Items.Placeable.Furniture.Pictures2>()
                .Add<Items.Placeable.Furniture.Pictures3>()
                .Add<Items.Placeable.Furniture.Pictures4>()
                .Add<Items.Placeable.Furniture.Pictures5>()
                .Add<Items.Placeable.Furniture.Pictures6>()
                .Register();
        }

		public override void ModifyNPCLoot(NPCLoot npcLoot)
		{
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Orange>()));
		}

		// Make this Town NPC teleport to the King and/or Queen statue when triggered. Return toKingStatue for only King Statues. Return !toKingStatue for only Queen Statues. Return true for both.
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
				else {
					position.Y = Math.Sign(position.Y) * 20;
				}

				Dust.NewDustPerfect(NPC.Center + position, ModContent.DustType<Sparkle>(), Vector2.Zero).noGravity = true;
			}
		}

		public void UpdateStats()
		{
            var changedNPC = NPC.Changed();
            changedNPC.AdjustStatScaling(NPC);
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
			projType = ModContent.ProjectileType<OrangeProjectile>();
			attackDelay = 1;
		}

		public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset) 
        {
			multiplier = 12f;
			randomOffset = 2f;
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
                        hatId = ItemID.Heart;
                        break;
                    case SeasonalEvent.Fiesta:
                        modHat = "Content/Items/SombreroHat";
                        break;
                    case SeasonalEvent.Oktoberfest:
                        changedNPC.HasBeer = true;
                        modHat = "Content/Items/AlpineHat";
                        break;
                    case SeasonalEvent.Halloween:
                        hatId = ItemID.WizardHat;
                        break;
                    case SeasonalEvent.XMas:
                        hatId = ItemID.SantaHat;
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

        private void UpdateHatPosition(int frameHeight)
        {
            var changedNPC = NPC.Changed();
            var frame = NPC.frame;

            var hatXOffset = 0;
            var hatYOffset = -43;

            // Adjust hat postion when sitting
            // 18 = sitting frame
            var fr = frame.Top / frameHeight;
            if (fr == 18 || fr == 22 || fr == 23)
            {
                hatXOffset = 8;
                hatYOffset = -32;
            }
            else if (fr == 19 || fr == 20 || fr == 21)
            {
                hatYOffset = -32;
            }

            changedNPC.HatXOffset = hatXOffset;
            changedNPC.HatYOffset = hatYOffset;
        }

        private void UpdateBeerPosition(int frameHeight)
        {
            var changedNPC = NPC.Changed();
            var beerXOffset = 6;
            var beerYOffset = 2;
            var frame = NPC.frame;
            var fr = frame.Top / frameHeight;

            if (fr == 1 || fr == 13 || fr == 14 || fr == 15 || fr == 35 || fr == 36 || fr == 37)
            {
                beerXOffset = 5;
            }
            else if (fr == 6 || fr == 7 || fr == 8 || fr == 28 || fr == 29 || fr == 30)
            {
                beerXOffset = 11;
            }

            changedNPC.BeerXOffset = beerXOffset;
            changedNPC.BeerYOffset = beerYOffset;
        }

        public bool IsGrounded()
        {
            return NPC.velocity.Y == 0f;
        }

        public bool IsSitting()
        {
            return NPC.ai[0] == 5f;
        }
    }
}