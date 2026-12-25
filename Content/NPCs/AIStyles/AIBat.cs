using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ChangedSpecialMod.Content.NPCs.AIStyles
{
    public static class AIBat
    {
        public static void Update(NPC npc)
        {
            npc.noGravity = true;

            var others = new List<NPC>();
            others = Main.npc.Where(x => x.active && x.type == npc.type).OrderBy(x => x.whoAmI).ToList();
            var othersBeforeMe = others.Where(x => x.whoAmI < npc.whoAmI).ToList();

            // Prevent clumping together with same-type NPCs
            if (othersBeforeMe.Any())
            {
                foreach (var otherBeforeMe in othersBeforeMe)
                {
                    var distSqr = Vector2.DistanceSquared(otherBeforeMe.Center, npc.Center);
                    if (distSqr < 16 * 16)
                    {
                        npc.velocity *= 0.8f;
                        return;
                    }
                    if (distSqr < 32 * 32)
                    {
                        npc.velocity *= 0.85f;
                        return;
                    }
                    if (distSqr < 48 * 48)
                    {
                        npc.velocity *= 0.9f;
                        return;
                    }
                    if (distSqr < 64 * 64)
                    {
                        npc.velocity *= 0.95f;
                        return;
                    }
                }
            }

            if (npc.collideX)
            {
                npc.velocity.X = npc.oldVelocity.X * -0.5f;
                if (npc.direction == -1 && npc.velocity.X > 0f && npc.velocity.X < 2f)
                {
                    npc.velocity.X = 2f;
                }
                if (npc.direction == 1 && npc.velocity.X < 0f && npc.velocity.X > -2f)
                {
                    npc.velocity.X = -2f;
                }
            }
            if (npc.collideY)
            {
                npc.velocity.Y = npc.oldVelocity.Y * -0.5f;
                if (npc.velocity.Y > 0f && npc.velocity.Y < 1f)
                {
                    npc.velocity.Y = 1f;
                }
                if (npc.velocity.Y < 0f && npc.velocity.Y > -1f)
                {
                    npc.velocity.Y = -1f;
                }
            }
            if (npc.type == NPCID.FlyingSnake)
            {
                int num201 = 1;
                int num202 = 1;
                if (npc.velocity.X < 0f)
                {
                    num201 = -1;
                }
                if (npc.velocity.Y < 0f)
                {
                    num202 = -1;
                }
                npc.TargetClosest();
                if (!Collision.CanHit(npc.position, npc.width, npc.height, Main.player[npc.target].position, Main.player[npc.target].width, Main.player[npc.target].height))
                {
                    npc.direction = num201;
                    npc.directionY = num202;
                }
            }
            else
            {
                npc.TargetClosest();
            }

            var xSpeedMax = 5f;     //6, 4
            var xDeaccel = 0.3f;    //0.1f
            var xAccel = 0.15f;      //0.05f

            var ySpeedMax = 3.0f;   //4.0, 1.5
            var yAccel = 0.3f;     //0.04f
            var yAccel2 = 0.2f;    //0.03f
            var yAccel3 = 0.35f;     //0.05f

            var dragonBoss = Main.npc.FirstOrDefault(x => x.active && x.type == ModContent.NPCType<CrystalDragonBoss>());
            if (dragonBoss != null)
            {
                xSpeedMax += (1f - (float)dragonBoss.life / (float)dragonBoss.lifeMax) * 3f;
                xSpeedMax += (1f - (float)dragonBoss.life / (float)dragonBoss.lifeMax) * 2f;
            }

            // facing left, speed greater than min xspeed
            if (npc.direction == -1 && npc.velocity.X > -xSpeedMax)
            {
                npc.velocity.X -= xDeaccel;
                if (npc.velocity.X > xSpeedMax)
                {
                    npc.velocity.X -= xDeaccel;
                }
                else if (npc.velocity.X > 0f)
                {
                    npc.velocity.X += xAccel;
                }
                if (npc.velocity.X < -xSpeedMax)
                {
                    npc.velocity.X = -xSpeedMax;
                }
            }
            else if (npc.direction == 1 && npc.velocity.X < xSpeedMax)
            {
                npc.velocity.X += xDeaccel;
                if (npc.velocity.X < -xSpeedMax)
                {
                    npc.velocity.X += xDeaccel;
                }
                else if (npc.velocity.X < 0f)
                {
                    npc.velocity.X -= xAccel;
                }
                if (npc.velocity.X > xSpeedMax)
                {
                    npc.velocity.X = xSpeedMax;
                }
            }
            // Direction up, ySpeed more than min ySpeed (min ySpeed means max speed moving up)
            if (npc.directionY == -1 && (double)npc.velocity.Y > -ySpeedMax)
            {
                npc.velocity.Y -= yAccel;
                if ((double)npc.velocity.Y > ySpeedMax)
                {
                    npc.velocity.Y -= yAccel3;
                }
                else if (npc.velocity.Y > 0f)
                {
                    npc.velocity.Y += yAccel2;
                }
                if ((double)npc.velocity.Y < -ySpeedMax)
                {
                    npc.velocity.Y = -ySpeedMax;
                }
            }
            // Direction down, ySpeed less than max ySpeed (max ySpeed means max speed moving down)
            else if (npc.directionY == 1 && (double)npc.velocity.Y < ySpeedMax)
            {
                // Add base speed down
                npc.velocity.Y += yAccel;
                // Add more speed if going up faster than min ySpeed?
                if ((double)npc.velocity.Y < -ySpeedMax)
                {
                    npc.velocity.Y += yAccel3;
                }
                // Reduce speed down if going up less than min ySpeed?!
                else if (npc.velocity.Y < 0f)
                {
                    npc.velocity.Y -= yAccel2;
                }
                // Clamp ySpeed
                if ((double)npc.velocity.Y > ySpeedMax)
                {
                    npc.velocity.Y = ySpeedMax;
                }
            }

            npc.ai[1] += 1f;
            if (npc.type == NPCID.VampireBat)
            {
                npc.ai[1] += 1f;
            }
            if (npc.ai[1] > 200f)
            {
                if (!Main.player[npc.target].wet && Collision.CanHit(npc.position, npc.width, npc.height, Main.player[npc.target].position, Main.player[npc.target].width, Main.player[npc.target].height))
                {
                    npc.ai[1] = 0f;
                }
                float num211 = 0.2f;
                float num212 = 0.1f;
                float num213 = 4f;
                float num214 = 1.5f;

                if (npc.ai[1] > 1000f)
                {
                    npc.ai[1] = 0f;
                }

                npc.ai[2] += 1f;
                if (npc.ai[2] > 0f)
                {
                    if (npc.velocity.Y < num214)
                    {
                        npc.velocity.Y += num212;
                    }
                }
                else if (npc.velocity.Y > 0f - num214)
                {
                    npc.velocity.Y -= num212;
                }
                if (npc.ai[2] < -150f || npc.ai[2] > 150f)
                {
                    if (npc.velocity.X < num213)
                    {
                        npc.velocity.X += num211;
                    }
                }
                else if (npc.velocity.X > 0f - num213)
                {
                    npc.velocity.X -= num211;
                }
                if (npc.ai[2] > 300f)
                {
                    npc.ai[2] = -300f;
                }
            }

            return;
        }
    }
}
