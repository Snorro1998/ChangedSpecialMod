using ChangedSpecialMod.Content.Biomes;
using ChangedSpecialMod.Content.Projectiles;
using ChangedSpecialMod.Utilities;
using Microsoft.Xna.Framework;
using System;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;

namespace ChangedSpecialMod.Content.NPCs
{
    [LegacyName("Spike")]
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
            CircleShards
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

        public override void SetStaticDefaults() 
        {
			Main.npcFrameCount[Type] = 7;
            //ChangedUtils.HideFromBestiary(this);
        }

		public override void SetDefaults() 
        {
			NPC.width = 96;
			NPC.height = 96;
            NPC.damage = 40;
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
            changedNPC.GooType = GooType.None;
        }

        private void SwitchState(ActionState newState)
        {
            AIState = (float)newState;
            AITimer = 0;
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

            if (!NPC.HasValidTarget)
                return;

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

            NPC.ai[1]++;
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

            NPC.ai[1]++;
        }

        public void StateSlamDown()
        {
            NPC.noTileCollide = false;
            var maxYSpeed = 20f;
            var yAccel = 0.5f;

            if (AITimer == 0)
                SwitchAnimation(animSlam);

            if (AITimer > 90 || (AITimer > 10 && NPC.velocity.Y == 0))
            {
                NPC.velocity = Vector2.Zero;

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
                var anglePerGlob = Math.PI / nGlobs;

                for (int i = 0; i < nGlobs; i++)
                {
                    var xSpeed = (float)Math.Cos(i * anglePerGlob);
                    var ySpeed = (float)Math.Sin(i * anglePerGlob);
                    Projectile.NewProjectile(NPC.GetSource_FromThis(), pos, new Vector2(xSpeed, ySpeed) * -10, ModContent.ProjectileType<WhiteLatexProjectile>(), 10, 0f, Main.myPlayer, 0f);
                }

                // Deerclops screen shake
                PunchCameraModifier modifier4 = new PunchCameraModifier(NPC.Center, new Vector2(0f, -1f), 20f, 6f, 30, 1000f, "Deerclops");
                Main.instance.CameraModifiers.Add(modifier4);

                //SoundEngine.PlaySound(Sounds.SoundPlush, NPC.Center);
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

            if (NPC.ai[1] == 0)
            {
                if (Main.npc.Where(x => x.active && x.type == ModContent.NPCType<YufengCubTurbo>()).ToList().Count >= 10)
                {
                    SwitchState(ActionState.CircleShards);
                    return;
                }

                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
            }

            if (NPC.ai[1] > 120)
            {
                SwitchState(ActionState.Idle);
                return;
            }

            if (NPC.ai[1] % 30 == 0)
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

            NPC.ai[1]++;
        }

        public void StateCircleShards()
        {
            NPC.noTileCollide = true;

            if (NPC.ai[1] == 0)
            {
                SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
            }

            if (NPC.ai[1] > 120)
            {
                SwitchState(ActionState.Idle);
                return;
            }

            if (NPC.ai[1] % 5 == 0)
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

                Projectile.NewProjectile(
                    NPC.GetSource_FromAI(),
                    pos,
                    -vel * speedMulti,
                    ProjectileID.FrostWave,
                    25,
                    0f
                );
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

            NPC.ai[1]++;
        }

        public override void FindFrame(int frameHeight)
        {
            NPC.gfxOffY = 8;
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
            NPC.frame.Y = imageIndex * frameHeight;
        }
    }
}
