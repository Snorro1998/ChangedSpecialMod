using ChangedSpecialMod.Common.Systems;
using ChangedSpecialMod.Content.Biomes;
using ChangedSpecialMod.Content.Projectiles;
using ChangedSpecialMod.Utilities;
using Microsoft.Xna.Framework;
using System;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ChangedSpecialMod.Content.NPCs
{
    [AutoloadBossHead]
    public class CrystalDragonBoss : ModNPC
	{
        private enum ActionState
        {
            Idle,
            MoveAbovePlayer,
            SlamDown,
            SlamDownGround,
            GetUp,
            CircleYufeng,
            CircleShards,
            Dash,
            Leave
        }

        // Use names and logic similar to GameMaker
        public double imageSpeed = 10D;
        public int imageIndex = 0;
        public int ImageLength { get { return animation.Length; } }
        public bool Loop = true;
        public double imageCounter = 0D;

        public int[] animation = new int[] { 0, 1};
        public int[] animFly = new int[] { 0, 1, 2, 3, 2, 1 };
        public int[] animSlam = new int[] { 4 };
        public int[] animSlamContact = new int[] { 5 };
        public int[] animGetUp = new int[] { 6 };

        public ref float AIState => ref NPC.ai[0];
        public ref float AITimer => ref NPC.ai[1];
        public ref float AIAttackCounter => ref NPC.ai[2];
        public ref float AIStateVar => ref NPC.ai[3];

        public override void SetStaticDefaults() 
        {
			Main.npcFrameCount[Type] = 7;
            NPCID.Sets.NPCBestiaryDrawModifiers value = new NPCID.Sets.NPCBestiaryDrawModifiers()
            {
                Velocity = 1f,
                Scale = 0.5f,
                PortraitScale = 0.5f
            };
            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
        }

		public override void SetDefaults() 
        {
			NPC.width = 128;
			NPC.height = 128;
            NPC.damage = 50;
            NPC.defense = 20;
            NPC.lifeMax = 20000;
            NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
			NPC.value = 60f;
			NPC.knockBackResist = 0f;
            NPC.aiStyle = -1;
            NPC.boss = true;
            NPC.noGravity = true;
            AIType = NPCID.None;
			AnimationType = NPCID.None;
            SpawnModBiomes = new int[] { ModContent.GetInstance<BlackLatexSurfaceBiome>().Type };

            var changedNPC = NPC.Changed();
            changedNPC.GooType = GooType.Black;
            changedNPC.DefaultHitEffect = true;
            changedNPC.HitEffectScale = 2;
        }

        public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
        {
            bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
            {
                new FlavorTextBestiaryInfoElement(Language.GetTextValue("Mods.ChangedSpecialMod.NPCs.CrystalDragonBoss.Description")),
            });
        }

        private void SwitchState(ActionState newState)
        {
            AIState = (float)newState;
            AITimer = 0;
            AIStateVar = 0;
            NPC.netUpdate = true;
        }

        private void SwitchAnimation(int[] newAnimation)
        {
            imageCounter = 0;
            animation = newAnimation;
        }

        public override void OnSpawn(IEntitySource source)
        {
            SwitchState(ActionState.Idle);
            SwitchAnimation(animFly);
        }

        public override void AI()
        {
            if (!NPC.HasValidTarget)
                NPC.TargetClosest(false);

            if (AIState == (float)ActionState.Leave && NPC.HasValidTarget)
            {
                SwitchState(ActionState.Idle);
            }
            else if (AIState != (float)ActionState.Leave && !NPC.HasValidTarget)
            {
                SwitchState(ActionState.Leave);
            }

            switch (AIState)
            {
                case (float)ActionState.Idle:
                    StateIdle();
                    break;
                case (float)ActionState.MoveAbovePlayer:
                    StateMoveAbovePlayer();
                    break;
                case (float)ActionState.SlamDown:
                    StateSlamDown();
                    break;
                case (float)ActionState.SlamDownGround:
                    StateSlamDownGround();
                    break;
                case (float)ActionState.GetUp:
                    StateGetUp();
                    break;
                case (float)ActionState.CircleYufeng:
                    StateCircleYufeng();
                    break;
                case (float)ActionState.CircleShards:
                    StateCircleShards();
                    break;
                case (float)ActionState.Dash:
                    StateDash();
                    break;
                case (float)ActionState.Leave:
                    StateLeave();
                    break;
            }
        }

        public void StateIdle()
        {
            NPC.noTileCollide = true;
            NPC.rotation = 0;
            var target = Main.player[NPC.target];
            var pos = NPC.Center;
            var targetPos = target.Center;
            var distFromPlayer = 20 * 16;

            var xSpeedMax = 8f;
            var xAccel = 0.2f;

            if (AITimer == 0)
            {
                SwitchAnimation(animFly);
                NPC.TargetClosest(false);
            }

            if (AITimer == 3 * 60)
            {
                if (AIAttackCounter == 0)
                {
                    AIAttackCounter++;
                    SwitchState(ActionState.MoveAbovePlayer);
                }
                else if (AIAttackCounter == 1)
                {
                    AIAttackCounter++;
                    SwitchState(ActionState.CircleYufeng); //CircleYufeng
                }
                else if (AIAttackCounter == 2)
                {
                    AIAttackCounter++;
                    SwitchState(ActionState.MoveAbovePlayer);
                }
                else if (AIAttackCounter == 3)
                {
                    AIAttackCounter++;
                    SwitchState(ActionState.Dash);
                }
                else
                {
                    AIAttackCounter = 0;
                    SwitchState(ActionState.CircleShards);
                }
                return;
            }

            if (NPC.direction == -1)
            {
                targetPos.X -= distFromPlayer;

                if (NPC.velocity.X > -xSpeedMax)
                {
                    NPC.velocity.X -= xAccel;
                }

                if (pos.X <= targetPos.X)
                {
                    NPC.direction = 1;
                }
            }
            else
            {
                targetPos.X += distFromPlayer;

                if (NPC.velocity.X < xSpeedMax)
                {
                    NPC.velocity.X += xAccel;
                }

                if (pos.X >= targetPos.X)
                {
                    NPC.direction = -1;
                }
            }

            if (NPC.directionY == -1)
            {
                targetPos.Y -= 20 * 16; // 15

                if (NPC.velocity.Y > -xSpeedMax)
                {
                    NPC.velocity.Y -= xAccel;
                }

                if (pos.Y <= targetPos.Y)
                {
                    NPC.directionY = 1;
                }
            }
            else
            {
                targetPos.Y -= 15 * 16; // 15

                if (NPC.velocity.Y < xSpeedMax)
                {
                    NPC.velocity.Y += xAccel;
                }

                if (pos.Y >= targetPos.Y)
                {
                    NPC.directionY = -1;
                }
            }

            if (NPC.velocity.X < 0)
                NPC.spriteDirection = -1;
            else if (NPC.velocity.X > 0)
                NPC.spriteDirection = 1;

            AITimer++;
        }

        public void StateLeave()
        {
            if (AITimer == 0)
                SwitchAnimation(animSlam);

            NPC.velocity.X *= 0.95f;
            NPC.velocity.Y -= 1;

            if (NPC.position.Y < -NPC.height)
            {
                NPC.active = false;
                NPC.netUpdate = true;
                return;
            }

            AITimer++;
        }

        public void StateDash()
        {
            NPC.noTileCollide = true;
            var target = Main.player[NPC.target];
            var pos = NPC.Center;
            var targetPos = target.Center;

            int nDashes = 2 + (int)((1f - (float)NPC.life / (float)NPC.lifeMax) * 3f);
            int dashTime = 120;

            if (AITimer >= nDashes * dashTime)
            {
                SwitchState(ActionState.Idle);
                return;
            }

            if (NPC.velocity.X > 0)
                NPC.spriteDirection = 1;
            else
                NPC.spriteDirection = -1;

            /*
            var sprRot = NPC.velocity.ToRotation();
            if (NPC.spriteDirection == 1)
            {
                NPC.rotation = sprRot;
            }
            else
            {
                NPC.rotation = (float)(Math.PI) + sprRot;
            }
            */

            // Begin dash
            if (AITimer % dashTime == 0)
            {
                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
                var directionToTarget = targetPos - pos;
                directionToTarget = directionToTarget.SafeNormalize(Vector2.Zero);
                NPC.velocity = 20 * directionToTarget;
            }
            // Dashing
            else
            {
                var posDir = targetPos - pos;
                var currentVelocity = NPC.velocity.Length();

                var currentDir = NPC.velocity.SafeNormalize(Vector2.Zero);
                var targetDir = posDir.SafeNormalize(Vector2.Zero);

                float maxTurn = MathHelper.ToRadians(0.5f);
                float angleDifference = currentDir.ToRotation().AngleTowards(targetDir.ToRotation(), maxTurn);
                var newDir = angleDifference.ToRotationVector2();

                NPC.velocity = newDir * currentVelocity;

                if (NPC.velocity.X > 0 && pos.X > targetPos.X ||
                    NPC.velocity.X < 0 && pos.X < targetPos.X)
                {
                    NPC.velocity *= 0.95f;
                }

                var tmpTime = AITimer % dashTime;
                var timeFromEnd = 20;

                if (tmpTime < dashTime - timeFromEnd && NPC.velocity.Length() < 0.1f)
                {
                    var diff = dashTime - tmpTime;
                    AITimer += (diff - timeFromEnd);
                }
            }

            AITimer++;
        }

        public void StateMoveAbovePlayer()
        {
            NPC.noTileCollide = true;
            var target = Main.player[NPC.target];
            
            var targetPos = target.Center;
            targetPos.Y -= 20 * 16; // 15
            var pos = NPC.Center;
            var tmpPos = pos;
            tmpPos.Y = targetPos.Y;

            var xSpeedMax = 12f; //8
            var xAccel = 0.3f; // .2

            if (Math.Abs(pos.X - targetPos.X) < 30 && pos.Y <= target.Center.Y)
            {
                NPC.velocity = Vector2.Zero;
                SwitchState(ActionState.SlamDown);
                return;
            }

            if (NPC.direction == -1)
            {
                if (NPC.velocity.X > -xSpeedMax)
                {
                    NPC.velocity.X -= xAccel;
                }

                if (pos.X <= targetPos.X)
                {
                    NPC.direction = 1;
                }
            }
            else
            {
                if (NPC.velocity.X < xSpeedMax)
                {
                    NPC.velocity.X += xAccel;
                }

                if (pos.X >= targetPos.X)
                {
                    NPC.direction = -1;
                }
            }

            if (NPC.directionY == -1)
            {
                if (NPC.velocity.Y > -xSpeedMax)
                {
                    NPC.velocity.Y -= xAccel;
                }

                if (pos.Y <= targetPos.Y)
                {
                    NPC.directionY = 1;
                }
            }
            else
            {
                if (NPC.velocity.Y < xSpeedMax)
                {
                    NPC.velocity.Y += xAccel;
                }

                if (pos.Y >= targetPos.Y)
                {
                    NPC.directionY = -1;
                }
            }

            if (NPC.velocity.X < 0)
                NPC.spriteDirection = -1;
            else if (NPC.velocity.X > 0)
                NPC.spriteDirection = 1;

            AITimer++;
        }

        public void StateSlamDown()
        {
            NPC.noTileCollide = false;
            var maxYSpeed = 20f;
            var yAccel = 0.5f;
            NPC.damage = 2 * NPC.defDamage;

            if (AITimer == 0)
                SwitchAnimation(animSlam);

            if (AITimer > 90 || (AITimer > 10 && NPC.velocity.Y == 0))
            {
                NPC.velocity = Vector2.Zero;
                SwitchState(ActionState.SlamDownGround);
                return;
            }

            if (NPC.velocity.Y < maxYSpeed)
                NPC.velocity.Y += yAccel;

            AITimer++;
        }

        public void StateSlamDownGround()
        {
            if (AITimer == 0)
            {
                SwitchAnimation(animSlamContact);
                // Taken from golem hitting the ground
                SoundEngine.PlaySound(in SoundID.Item14, NPC.position);
                for (int l = (int)NPC.position.X - 20; l < (int)NPC.position.X + NPC.width + 40; l += 20)
                {
                    for (int m = 0; m < 4; m++)
                    {
                        int num5 = Dust.NewDust(new Vector2(NPC.position.X - 20f, NPC.position.Y + (float)NPC.height), NPC.width + 20, 4, 31, 0f, 0f, 100, default(Color), 1.5f);
                        Main.dust[num5].velocity *= 0.2f;
                    }
                    int num6 = Gore.NewGore(NPC.GetSource_FromThis(), new Vector2(l - 20, NPC.position.Y + (float)NPC.height - 8f), default(Vector2), Main.rand.Next(61, 64));
                    Main.gore[num6].velocity *= 0.4f;
                }

                // Make goo globs
                var pos = NPC.Center;
                var nGlobs = 10;

                nGlobs = 8 + (int)((1f - (float)NPC.life / (float)NPC.lifeMax) * 8f);

                var anglePerGlob = Math.PI / nGlobs;

                var projDamage = 25;
                var projType = ModContent.ProjectileType<BlackLatexProjectile>();

                for (int i = 0; i < nGlobs; i++)
                {
                    var xSpeed = (float)Math.Cos(i * anglePerGlob);
                    var ySpeed = (float)Math.Sin(i * anglePerGlob);
                    Projectile.NewProjectile(NPC.GetSource_FromThis(), pos, new Vector2(xSpeed, ySpeed) * -10, projType, projDamage, 0f, Main.myPlayer, 0f);
                }

                // Deerclops screen shake
                PunchCameraModifier modifier4 = new PunchCameraModifier(NPC.Center, new Vector2(0f, -1f), 20f, 6f, 30, 1000f, "Deerclops");
                Main.instance.CameraModifiers.Add(modifier4);
            }
            else
            {
                NPC.damage = NPC.defDamage;
            }

            if (AITimer >= 30)
            {
                SwitchState(ActionState.GetUp);
                return;
            }

            AITimer++;
        }

        public void StateGetUp()
        {
            if (AITimer == 0)
            {
                SwitchAnimation(animSlamContact);
                //SwitchAnimation(animGetUp);
            }

            if (AITimer >= 30)
            {
                SwitchState(ActionState.Idle);
                return;
            }

            AITimer++;
        }

        public void StateCircleYufeng()
        {
            NPC.noTileCollide = true;

            if (AITimer == 0)
            {
                if (Main.npc.Where(x => x.active && x.type == ModContent.NPCType<YufengCubTurbo>()).ToList().Count >= 10)
                {
                    SwitchState(ActionState.CircleShards);
                    return;
                }

                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
            }

            if (AITimer > 120)
            {
                SwitchState(ActionState.Idle);
                return;
            }

            if (AITimer % 30 == 0)
            {
                var pos = NPC.Center;
                var tile = Framing.GetTileSafely(pos);
                var b = tile.HasTile;
                if (!tile.HasTile || !Main.tileSolid[tile.TileType])
                {
                    var entitySource = new EntitySource_SpawnNPC("ChangedUtils");
                    NPC.NewNPC(entitySource, (int)pos.X, (int)pos.Y, ModContent.NPCType<YufengCubTurbo>());
                }
            }

            if (NPC.velocity == Vector2.Zero)
            {
                NPC.velocity = new Vector2(10, 0);
            }

            NPC.velocity = NPC.velocity.SafeNormalize(new Vector2(1, 0)) * 10;

            float rotationAngle = MathHelper.ToRadians(-NPC.spriteDirection * 6f);
            NPC.velocity = NPC.velocity.RotatedBy(rotationAngle);

            var sprRot = NPC.velocity.ToRotation();
            if (NPC.spriteDirection == 1)
            {
                NPC.rotation = sprRot;
            }
            else
            {
                NPC.rotation = (float)(Math.PI) + sprRot;
            }
                //NPC.rotation = NPC.velocity.ToRotation();

            AITimer++;
        }

        public void StateCircleShards()
        {
            NPC.noTileCollide = true;

            if (AITimer == 0)
            {
                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
            }

            if (AITimer > 120)
            {
                SwitchState(ActionState.Idle);
                return;
            }

            if (AITimer % 5 == 0)
            {
                var pos = NPC.Center;
                var vel = NPC.velocity.SafeNormalize(new Vector2(1, 0));
                var speedMulti = 8;

                Projectile.NewProjectile(
                    NPC.GetSource_FromAI(),
                    pos,
                    vel * speedMulti,
                    ProjectileID.FrostWave,
                    25,
                    0f
                );

                if (NPC.life < NPC.lifeMax / 2)
                {
                    Projectile.NewProjectile(
                        NPC.GetSource_FromAI(),
                        pos,
                        -vel * speedMulti,
                        ProjectileID.FrostWave,
                        25,
                        0f
                    );
                }
            }

            if (NPC.velocity == Vector2.Zero)
            {
                NPC.velocity = new Vector2(10, 0);
            }

            NPC.velocity = NPC.velocity.SafeNormalize(new Vector2(1, 0)) * 10;

            float rotationAngle = MathHelper.ToRadians(-NPC.spriteDirection * 6f);
            NPC.velocity = NPC.velocity.RotatedBy(rotationAngle);

            var sprRot = NPC.velocity.ToRotation();
            if (NPC.spriteDirection == 1)
            {
                NPC.rotation = sprRot;
            }
            else
            {
                NPC.rotation = (float)(Math.PI) + sprRot;
            }
            //NPC.rotation = NPC.velocity.ToRotation();

            AITimer++;
        }

        public override void FindFrame(int frameHeight)
        {
            imageCounter += imageSpeed;
            if (imageCounter >= ImageLength * 60)
            {
                if (Loop)
                    imageCounter %= ImageLength * 60;
                else
                    imageCounter = ImageLength * 60 - 1;
            }

            var arrayIndex = (int)(imageCounter / 60D);
            imageIndex = animation[arrayIndex];

            if (NPC.IsABestiaryIconDummy)
            {
                imageIndex = 5;
            }


            if (imageIndex == 4)
                NPC.gfxOffY = 32;
            else if (imageIndex == 5)
                NPC.gfxOffY = 8f;
            else
                NPC.gfxOffY = 96;
            
            
            NPC.frame.Y = imageIndex * frameHeight;
        }

        public override void OnKill()
        {
            DownedBossSystem.DownedCrystalDragon = true;
        }

        public override void HitEffect(NPC.HitInfo hit)
        {
            if (NPC.life <= 0)
            {
                if (!Main.dedServ)
                {
                    Gore.NewGore(NPC.GetSource_Death(), NPC.position, NPC.velocity, Mod.Find<ModGore>("CrystalDragon1").Type, 1f);

                    Gore.NewGore(NPC.GetSource_Death(), NPC.position, NPC.velocity, Mod.Find<ModGore>("CrystalDragon2").Type, 1f);
                    Gore.NewGore(NPC.GetSource_Death(), NPC.position, NPC.velocity, Mod.Find<ModGore>("CrystalDragon2").Type, 1f);

                    Gore.NewGore(NPC.GetSource_Death(), NPC.position, NPC.velocity, Mod.Find<ModGore>("CrystalDragon3").Type, 1f);
                    Gore.NewGore(NPC.GetSource_Death(), NPC.position, NPC.velocity, Mod.Find<ModGore>("CrystalDragon3").Type, 1f);
                    Gore.NewGore(NPC.GetSource_Death(), NPC.position, NPC.velocity, Mod.Find<ModGore>("CrystalDragon3").Type, 1f);
                    Gore.NewGore(NPC.GetSource_Death(), NPC.position, NPC.velocity, Mod.Find<ModGore>("CrystalDragon3").Type, 1f);
                }
            }
        }
    }
}
