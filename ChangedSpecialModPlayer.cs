using ChangedSpecialMod.Assets;
using ChangedSpecialMod.Common.Configs;
using ChangedSpecialMod.Common.Systems;
using ChangedSpecialMod.Content.Achievements;
using ChangedSpecialMod.Content.Buffs;
using ChangedSpecialMod.Content.Items.Armor;
using ChangedSpecialMod.Content.Mounts;
using ChangedSpecialMod.Content.NPCs;
using ChangedSpecialMod.Content.NPCs.Drunk;
using ChangedSpecialMod.Content.Projectiles;
using ChangedSpecialMod.Content.Tiles.Furniture;
using ChangedSpecialMod.Content.Walls;
using ChangedSpecialMod.Utilities;
using Microsoft.Xna.Framework;
using System;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Events;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ChangedSpecialMod
{
    public class Transfur
    {
        public int npcType = -1;
        private string baseTexturePath = "ChangedSpecialMod/Content/NPCs/";
        public string npcName = "WhiteGoop";
        public int nFrames = 3;
        public GooType gooType = GooType.Invalid;
        public Color gooColor = Color.White;

        public float lifeMultiplier = 1f;
        public int extraDefense = 0;
        public int extraMinions = 0;
        public float speedMultiplier = 1f;
        // Used by goops
        public float speedMultiplierAirborn = -1f;
        public float damageBonus = 0;
        public float jumpHeightMultiplier = 1;
        public float jumpSpeedMultiplier = 1;

        // Water
        public bool ignoreWater = false;
        public bool rotateInWater = false;
        public float waterSpeedMultiplier = 1f;
        public bool waterBreathing = false;
        public bool waterBreathingCalamity = false;

        // Abilities
        public bool tentacleAbility = false;

        // Biome bonus
        public bool bonusDesert = false;
        public bool bonusSnow = false;
        public bool bonusOcean = false;

        public float baseScaleMultiplier = 1;

        public string GetTexturePath()
        {
            return baseTexturePath + npcName;
        }

        // This is not needed for vanilla, but it is needed if you don't  
        // want the damaging effects of the Abyss from Calamity
        // Set breath to 10X the max value so the meter won't flicker rapidly
        private void CalamityAbyssBreathing(ref Player player)
        {
            player.breath = 2000;
            player.breathCD = 0;
        }

        public void UpdatePlayerLifeRegen(Player player)
        {
            if (bonusDesert && (player.ZoneDesert || player.ZoneUndergroundDesert))
                player.lifeRegen += 10;
            else if (bonusSnow && player.ZoneSnow)
                player.lifeRegen += 10;
            else if (bonusOcean && player.wet && (player.Center.X / 16 <= WorldGen.beachDistance || player.Center.X / 16 >= Main.maxTilesX - WorldGen.beachDistance))
                player.lifeRegen += 10;
        }

        public void UpdatePlayerStats(Player player)
        {
            var speedMulti = 1f;
            if (speedMultiplierAirborn != -1)
            {
                // Should have a grounded check, because this is also true at the apex of the jump
                if (player.velocity.Y != 0)
                    speedMulti = speedMultiplierAirborn;
                else
                    speedMulti = speedMultiplier;
            }
            else
                speedMulti = speedMultiplier;

            if (player.wet)
                speedMulti *= waterSpeedMultiplier;

            Player.jumpSpeed *= jumpSpeedMultiplier;
            Player.jumpHeight = (int)(Player.jumpHeight * jumpHeightMultiplier);
            player.statDefense += extraDefense;
            player.statLifeMax2 = (int)(player.statLifeMax2 * lifeMultiplier);
            player.moveSpeed *= speedMulti;
            player.accRunSpeed = (int)(player.accRunSpeed * speedMulti);
            player.maxMinions += extraMinions;
            //player.maxRunSpeed = (int)(player.maxRunSpeed * speedMulti);
            player.GetDamage<MeleeDamageClass>() += damageBonus;

            // Dont set it to false in case other mods also affect this value
            // It is set to false every update anyways
            if (ignoreWater)
            {
                player.ignoreWater = true;
                player.accFlipper = true;
            }
            if (player.wet)
            {
                if (waterBreathing)
                    player.AddBuff(BuffID.Gills, 1);
                if (waterBreathingCalamity)
                    CalamityAbyssBreathing(ref player);
            }

            // Wall climbing
            //player.spikedBoots = 2;
        }
    }

    public class ChangedSpecialModPlayer : ModPlayer
    {
        public Transfur TransfurTypeCurrent = null;

        public bool pictureViewerOpen = false;
        public int pictureIndex = -1;
        public bool hidePlayer = false;

        private int timerSlipSound = 0;
        private int intervalSlipSound = 20;

        // Terraria can't pause or stop sounds
        // So instead, we split the gas sound (fire.ogg) into 4 parts
        // And play them based on a timer
        // This will very likely cause issues if the game lags
        private int gasSoundCounter = 0;
        public int gasAmount = 0;
        public bool gas = false;

        public override void ProcessTriggers(TriggersSet triggersSet)
        {
            if (KeybindSystem.TransfurAttackKeybind.Current)
                TransfurAttack();
        }

        public override void ResetEffects()
        {
            var changedPlayer = Player.ChangedPlayer();
            changedPlayer.gas = false;
        }

        public override void UpdateBadLifeRegen()
        {
            if (gas)
            {
                // These lines zero out any positive lifeRegen. This is expected for all bad life regeneration effects
                if (Player.lifeRegen > 0)
                    Player.lifeRegen = 0;
                // Player.lifeRegenTime used to increase the speed at which the player reaches its maximum natural life regeneration
                // So we set it to 0, and while this debuff is active, it never reaches it
                Player.lifeRegenTime = 0;
                // lifeRegen is measured in 1/2 life per second. Therefore, this effect causes 8 life lost per second
                Player.lifeRegen -= 240;
            }
        }

        private void TransfurAttack()
        {
            if (TransfurTypeCurrent == null || !TransfurTypeCurrent.tentacleAbility)
                return;

            Vector2 aimDirection = Main.MouseWorld - Player.Center;
            aimDirection.Normalize();

            var projectileType = ModContent.ProjectileType<PlayerMollashProjectileStraight>();
            var mollashProjectile = Main.projectile.FirstOrDefault(x => x.active && x.type == projectileType);
            if (mollashProjectile != null)
                return;

            var items = Player.inventory.Where(x => x != null && !x.IsAir && x.ammo == AmmoID.None && !x.consumable).ToList();
            var highestItemDamage = items.Any() ? (int)(items.OrderByDescending(x => x.damage).FirstOrDefault().damage * 0.75f) : 10;

            var whipDamage = Math.Max(10, highestItemDamage);
            Projectile.NewProjectile(
                Player.GetSource_FromAI(),
                Player.Center,
                Vector2.Zero,
                projectileType,
                whipDamage,
                2f,
                -1,
                Player.whoAmI,
                aimDirection.ToRotation(),
                Player.direction
            );
        }

        public override void OnEnterWorld()
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                // Make it request all transfurs from the server
                ModPacket packet = ModContent.GetInstance<ChangedSpecialMod>().GetPacket();
                packet.Write((byte)ChangedSpecialMod.MessageType.RequestAllActiveTransfurs);
                packet.Send();
            }
        }

        public override void ModifyDrawInfo(ref PlayerDrawSet drawInfo)
        {
            var player = drawInfo.drawPlayer;
            var changedPlayer = player.ChangedPlayer();
            if (changedPlayer.TransfurTypeCurrent != null)
            {
                drawInfo.colorHair = Color.Transparent;
                drawInfo.colorEyeWhites = Color.Transparent;
                drawInfo.colorEyes = Color.Transparent;
                drawInfo.colorHead = Color.Transparent;
                drawInfo.colorBodySkin = Color.Transparent;
                drawInfo.colorLegs = Color.Transparent;
                drawInfo.colorShirt = Color.Transparent;
                drawInfo.colorUnderShirt = Color.Transparent;
                drawInfo.colorPants = Color.Transparent;
                drawInfo.colorShoes = Color.Transparent;
                drawInfo.colorArmorHead = Color.Transparent;
                drawInfo.colorArmorBody = Color.Transparent;
                drawInfo.colorMount = Color.Transparent;
                drawInfo.colorArmorLegs = Color.Transparent;
                drawInfo.colorElectricity = Color.Transparent;
                drawInfo.colorDisplayDollSkin = Color.Transparent;

                drawInfo.headGlowColor = Color.Transparent;
                drawInfo.bodyGlowColor = Color.Transparent;
                drawInfo.armGlowColor = Color.Transparent;
                drawInfo.legsGlowColor = Color.Transparent;
                drawInfo.ArkhalisColor = Color.Transparent;

                drawInfo.selectionGlowColor = Color.Transparent;
                drawInfo.itemColor = Color.Transparent;
                drawInfo.floatingTubeColor = Color.Transparent;
            }
            base.ModifyDrawInfo(ref drawInfo);
        }

        public void AddDebuff()
        {
            var pos = Player.Center.ToTileCoordinates();
            var tile = Framing.GetTileSafely(pos);

            var belowFan = false;
            var fanTileType = ModContent.TileType<Fan>();

            for (int y = -5; y < 0; y++)
            {
                var tmpTile = Framing.GetTileSafely(pos.X, pos.Y + y);
                if (tmpTile.HasTile && tmpTile.TileType == fanTileType && tmpTile.TileFrameX >= 18 * 3)
                {
                    belowFan = true;
                    break;
                }
            }

            var isGassed = false;
            if (tile.WallType == ModContent.WallType<LabGasRoomWall>() && !belowFan)
            {
                isGassed = true;
                if (gasAmount >= 240)
                    Player.AddBuff(ModContent.BuffType<GasDebuff>(), 10);
                gasAmount++;
            }
            else
                gasAmount -= 3;

            gasAmount = Math.Clamp(gasAmount, 0, 240);

            if (isGassed || gasAmount > 0)
            {
                if (gasSoundCounter == 0)
                    SoundEngine.PlaySound(Sounds.SoundFireP1);
                else if (gasSoundCounter == 120)
                    SoundEngine.PlaySound(Sounds.SoundFireP2);
                gasSoundCounter++;
                gasSoundCounter = gasSoundCounter % (4 * 60);
            }
            else
                gasSoundCounter = 0;

            if (ChangedUtils.HasWolfKingFightStarted())
            {
                var wolfPosition = Vector2.Zero;
                var wolfKingSpawn = Main.npc.FirstOrDefault(x => x.active && x.type == ModContent.NPCType<WolfKingSpawn>());
                if (wolfKingSpawn != null)
                    wolfPosition = wolfKingSpawn.Center;
                else
                {
                    var wolfKing = Main.npc.FirstOrDefault(x => x.active && x.type == ModContent.NPCType<WolfKing>());
                    if (wolfKing != null)
                        wolfPosition = wolfKing.Center;
                }

                if (wolfPosition != Vector2.Zero)
                {
                    foreach (var player in Main.ActivePlayers)
                    {
                        var playerPosition = player.Center;
                        var distance = Vector2.DistanceSquared(wolfPosition, playerPosition);
                        var minDistance = 16 * 200;
                        if (distance < minDistance * minDistance)
                        {
                            player.noBuilding = true;
                            player.AddBuff(BuffID.NoBuilding, 60);
                        }
                    }
                }
            }
        }
        public override void PreUpdateBuffs()
        {
            AddDebuff();
        }

        public override void OnHitByNPC(NPC npc, Player.HurtInfo hurtInfo)
        {
            var changedNPC = npc?.Changed();
            var changedPlayer = Player.ChangedPlayer();
            if (changedNPC != null && changedPlayer != null && changedNPC.GooType != GooType.Invalid && NPCConfig.Instance.NPCsCanTransfurPlayer)
            {
                var damage = hurtInfo.Damage;
                // Damage would kill player
                if (damage > Player.statLife && TransfurTypeCurrent == null)
                {
                    TransfurSystem.SetTransfurFromNPCType(Player.whoAmI, npc.type);
                    if (changedPlayer.TransfurTypeCurrent != null)
                    {
                        Player.statLife += damage;
                        Player.statLife += 50;
                    }
                }
            }

            base.OnHitByNPC(npc, hurtInfo);
        }

        public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource)
        {
            base.Kill(damage, hitDirection, pvp, damageSource);
            TransfurSystem.UntransfurPlayer(Player.whoAmI);
        }

        public void MakeCrystalsShinier()
        {
            var indexRed = ModContent.TileType<Content.Tiles.Furniture.CrystalRed>();
            var indexGreen = ModContent.TileType<Content.Tiles.Furniture.CrystalGreen>();
            var indexWhite = ModContent.TileType<Content.Tiles.Furniture.CrystalWhite>();

            if (Player.townNPCs > 0 && BirthdayParty.PartyIsUp)
            {
                Main.tileShine[indexRed] = 800;
                Main.tileShine[indexGreen] = 800;
                Main.tileShine[indexWhite] = 800;
            }
            else
            {
                Main.tileShine[indexRed] = 2400;
                Main.tileShine[indexGreen] = 2400;
                Main.tileShine[indexWhite] = 2400;
            }
        }

        public bool HasDisguiseSet()
        {
            var helmet = Player.armor[0];
            var breastplate = Player.armor[1];
            var hasDisguiseHelmet = helmet != null && helmet.type == ModContent.ItemType<DisguiseSetHelmet>();
            var hasDisguiseBreastplate = breastplate != null && breastplate.type == ModContent.ItemType<DisguiseSetBreastplate>();
            return hasDisguiseHelmet && hasDisguiseBreastplate;
        }

        public override bool CanBeHitByNPC(NPC npc, ref int cooldownSlot)
        {
            var changedNPC = npc.Changed();

            if (npc.HasBuff(BuffID.Lovestruck) && changedNPC.GooType != GooType.Invalid && !npc.boss)
                return false;

            if (TransfurTypeCurrent != null && changedNPC.GooType == TransfurTypeCurrent.gooType)
                return false;

            var hasDisguiseSet = HasDisguiseSet();

            if (hasDisguiseSet && changedNPC.GooType != GooType.Invalid && !npc.boss)
                return false;

            return base.CanBeHitByNPC(npc, ref cooldownSlot);
        }


        // Remove this once we made a copy of the projectile, which is hard due to how they are programmed
        // Add electrified debuff during experiment009 boss fight
        public override void OnHitByProjectile(Projectile proj, Player.HurtInfo hurtInfo)
        {
            if (proj.type == ProjectileID.VortexLightning && NPC.AnyNPCs(ModContent.NPCType<Experiment009>()))
            {
                Player.AddBuff(BuffID.Electrified, 60);
            }
        }

        public override void UpdateLifeRegen()
        {
            var changedPlayer = Player.ChangedPlayer();
            if (TransfurTypeCurrent != null)
            {
                TransfurTypeCurrent.UpdatePlayerLifeRegen(Player);
            }
        }

        public override void PostUpdateEquips()
        {
            var changedPlayer = Player.ChangedPlayer();
            if (TransfurTypeCurrent != null)
            {
                TransfurTypeCurrent.UpdatePlayerStats(Player);
                if (Player.mount.Active)
                    TransfurSystem.UntransfurPlayer(Player.whoAmI);
            }   
        }

        public override void PostUpdate()
        {
            if (Player.chest != -1 && IsNearOrangeStatue(Player, 20) && Main.projectile.Where(x => x.active && x.type == ModContent.ProjectileType<OrangeProjectile>()) != null)
            {
                ModContent.GetInstance<OrangeShrineAchievement>().Condition.Complete();
            }
        }

        public override void PostUpdateRunSpeeds()
        {
            if (Player != Main.LocalPlayer || Main.netMode == NetmodeID.Server)
                return;

            if (Player.mount.Active)
                return;

            if (!ChangedSpecialModClientConfig.Instance.SlipSound || Math.Abs(Player.velocity.X) < 0.2f)
                return;

            Point tilePos = Player.Bottom.ToTileCoordinates();
            Tile tile = Framing.GetTileSafely(tilePos);

            if (tile.WallType != ModContent.WallType<LabCrystalRoomWall>())
                return;

            if (tile.HasTile && tile.TileType == TileID.FrozenSlimeBlock)
            {
                timerSlipSound = (timerSlipSound + 1) % intervalSlipSound;
                if (timerSlipSound == 0)
                    SoundEngine.PlaySound(Sounds.SoundSlip, Player.Center);
            }
        }

        public static bool IsNearOrangeStatue(Player player, int radius)
        {
            Point center = player.Center.ToTileCoordinates();
            var orangeStatueTileType = ModContent.TileType<OrangeStatue>();

            for (int x = center.X - radius; x <= center.X + radius; x++)
            {
                for (int y = center.Y - radius; y <= center.Y + radius; y++)
                {
                    if (!WorldGen.InWorld(x, y))
                        continue;

                    Tile tile = Main.tile[x, y];

                    if (tile.HasTile && tile.TileType == orangeStatueTileType)
                        return true;
                }
            }

            return false;
        }

        public override void Initialize()
        {
            TransfurTypeCurrent = null;
            _npcType = -1;
        }
        
        public void SetTransfur(Transfur transfur)
        {
            if (transfur == null)
            {
                NpcType = -1;
                return;
            }

            NpcType = transfur.npcType;
        }

        private void ApplyUntransfur()
        {
            TransfurVisuals();
            TransfurTypeCurrent = null;
        }

        private int _npcType = -1;

        /// <summary>
        /// Network-authoritative transfur identifier.
        /// -1 means not transformed.
        /// </summary>
        public int NpcType
        {
            get => _npcType;
            set
            {
                if (_npcType == value)
                    return;

                _npcType = value;

                if (_npcType == -1)
                    ApplyUntransfur();
                else
                    ApplyTransfur(_npcType);
            }
        }

        public bool IsTransfurred => NpcType != -1;

        private void ApplyTransfur(int npcType)
        {
            TransfurSystem.InitTransfurTypes();
            Transfur transfur = null;

            foreach (var evolutionLine in TransfurSystem.EvolutionsLines.Values)
            {
                transfur = evolutionLine.FirstOrDefault(x => x.npcType == npcType);

                if (transfur != null)
                    break;
            }

            TransfurTypeCurrent = transfur;
            if (transfur != null && transfur.npcType == ModContent.NPCType<Purrpurr>())
            {
                Player.AddBuff(ModContent.BuffType<WhiskerStaffBuff>(), 60);
                int nCats = transfur.extraMinions + 1;
                for (int i = 0; i < nCats; i++)
                {
                    Projectile.NewProjectile(
                        Player.GetSource_FromAI(),
                        Player.Center,
                        Vector2.Zero,
                        ModContent.ProjectileType<WhiskerStaffProjectile>(),
                        10,
                        2f,
                        -1,
                        Player.whoAmI
                    );
                }
            }

            TransfurVisuals();
        }

        private void TransfurVisuals()
        {
            // Only spawn dust particles on the client
            if (Main.netMode != NetmodeID.Server)
            {
                if (TransfurTypeCurrent != null)
                {
                    var particleColor = TransfurTypeCurrent.gooColor;
                    var gooType = TransfurTypeCurrent.gooType;
                    var dustType = DustID.TintableDust;
                    if (gooType == GooType.Black || gooType == GooType.BlackOnly)
                        dustType = DustID.Asphalt;
                    else if (gooType == GooType.White || gooType == GooType.WhiteOnly)
                        dustType = DustID.SnowBlock;

                    var nParticles = 40;
                    for (int i = 0; i < nParticles; i++)
                    {
                        //var dust = Dust.NewDustDirect(Player.position, Player.width, Player.height, dustType, 0, 0, 1);
                        var dust = Dust.NewDustDirect(Player.position, Player.width, Player.height, dustType, 0, 0, 1, particleColor);
                        dust.velocity.X += Main.rand.NextFloat(-0.05f, 0.05f);
                        dust.velocity.Y += Main.rand.NextFloat(-0.05f, 0.05f);
                    }
                }
            }

            if (TransfurTypeCurrent != null)
                AudioSystem.PlayTransfurSound(Player.Center);
        }

        public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers)
        {
            // dmg = attack dmg − def × f
            // classic f = 0.5
            // expert f = 0.75
            // master f = 1
            // we stick to classic for now
            // attack has random chance to do - or + 15 percent

            // runspeed = 10 in hardmode, damage is 50?
            // so probably playerspeed is half mount runspeed
            if (Player.mount.Active && (Player.mount.Type == ModContent.MountType<WhiteLatexTaurMount>() && Math.Abs(Player.velocity.X) > Player.mount.RunSpeed * 0.8f))
            {
                var canSpawnHurtProjectile = true;
                foreach (var projectile in Main.ActiveProjectiles)
                {
                    if (projectile.type == ModContent.ProjectileType<InvisibleProjectile>() && projectile.ai[0] == npc.whoAmI)
                    {
                        canSpawnHurtProjectile = false;
                    }
                }

                modifiers.SourceDamage *= 0.85f;
                modifiers.Knockback *= 0f;


                var projectileVelocity = new Vector2(Math.Sign(Player.velocity.X) * 0.1f, 2);
                var projectileDamage = (int)(Math.Abs(Player.velocity.X) * 10);

                var dmgThatWillBeDealt = projectileDamage * 1.15 - npc.defense * 0.5f;
                
                // Set received damage to 0 if we likely instakill it
                if (dmgThatWillBeDealt > npc.life)
                    modifiers.Cancel();

                // Don't cancel the damage from the npc if he is immune or nearly immune to knockback
                var projectileKb = Math.Abs(Player.velocity.X) * 2;
                var appliedKb = projectileKb * npc.knockBackResist;
                if (appliedKb > 4)
                    modifiers.Cancel();

                if (canSpawnHurtProjectile)
                {
                    // Since we can't do something like NPC.StrikeNPC in vanilla, we spawn in an invisble projectile to do it
                    var hurtProjectile = Projectile.NewProjectileDirect(Player.GetSource_FromThis(), npc.Center, projectileVelocity, ModContent.ProjectileType<InvisibleProjectile>(), projectileDamage, projectileKb, Player.whoAmI, npc.whoAmI);
                }
            }
        }

        public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genGore, ref PlayerDeathReason damageSource)
        {
            if (damageSource.TryGetCausingEntity(out var Entity2) && Entity2 is NPC)
            {
                var deathReasonPath = "Mods.ChangedSpecialMod.DeathReasons.";

                var npc = Entity2 as NPC;
                if (npc.type == ModContent.NPCType<DarkLatexCubOfDoom>())
                    damageSource = PlayerDeathReason.ByCustomReason(Language.GetText($"{deathReasonPath}DarkLatexCubOfDoom1").ToNetworkText(Player.name));
                else if (npc.type == ModContent.NPCType<PuroWormHead>())
                    damageSource = PlayerDeathReason.ByCustomReason(Language.GetText($"{deathReasonPath}PuroWorm{Main.rand.Next(1, 2 + 1)}").ToNetworkText(Player.name));
                else if (npc.type == ModContent.NPCType<SquidDog>())
                    damageSource = PlayerDeathReason.ByCustomReason(Language.GetText($"{deathReasonPath}SquidDog{Main.rand.Next(1, 2 + 1)}").ToNetworkText(Player.name));
                else if (npc.type == ModContent.NPCType<Raccoon>())
                    damageSource = PlayerDeathReason.ByCustomReason(Language.GetText($"{deathReasonPath}Raccoon{Main.rand.Next(1, 2 + 1)}").ToNetworkText(Player.name));
                else if (npc.type == ModContent.NPCType<CrystalDragonBoss>() && npc.ai[0] == 2)
                    damageSource = PlayerDeathReason.ByCustomReason(Language.GetText($"{deathReasonPath}CrystalDragonSlam").ToNetworkText(Player.name));
            }

            return true;
        }
    }
}
