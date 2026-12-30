using ChangedSpecialMod.Common.Systems;
using ChangedSpecialMod.Utilities;
using System;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ChangedSpecialMod.Content.Items.Debug
{
    public class DebugItem : ModItem
    {
        public override void SetDefaults()
        {
            Item.value = Item.buyPrice(0, 1, 0, 0);
            Item.rare = ItemRarityID.Blue;
            Item.useAnimation = 1;
            Item.useTime = 1;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = false;
        }

        public override bool? UseItem(Player player)
        {
            try
            {
                var results = ChangedUtils.GetNPCChats("Puro", "Eclipse");
                int j = 0;
                foreach (var result in results)
                {
                    if (j > 50)
                        break;
                    ChangedSpecialMod.Instance.Logger.Info(result.Key);
                    j++;
                }
                //PrintProjectile();
            }
            catch
            {

            }
            //PrintModTileNames("PuroCompanion");
            //SayTileUnderPlayer(player);
            //DumpChatKeywords();
            
            return true;
        }

        public void PrintProjectile()
        {
            if (ModLoader.TryGetMod("ShanHai", out Mod mod))
            {
                if (mod.TryFind("TamedBeastMinionProj", out ModProjectile modProjectile))
                {
                    var projectileInWorld = Main.projectile.FirstOrDefault(
                        x => x.active && x.type == modProjectile.Type
                    );

                    if (projectileInWorld != null)
                    {
                        var kindProperty = projectileInWorld.ModProjectile?.GetType().GetProperty(
                            "Kind",
                            BindingFlags.Instance |
                            BindingFlags.NonPublic |
                            BindingFlags.Public
                        );

                        if (kindProperty != null)
                        {
                            var kind = kindProperty.GetValue(projectileInWorld.ModProjectile);
                            if (kind != null)
                                Main.NewText((int)kind);
                            return;// kind != null && (int)kind == 2;
                        }
                    }
                }
                /*
                var projs = mod.GetContent<ModProjectile>();

                foreach (var proj in projs)
                {
                    if (Main.projectile.FirstOrDefault(x => x.active && x.type == proj.Type) != null)
                    {
                        Main.NewText(proj.DisplayName);
                        Main.NewText(proj.Name);
                    }
                }
                */
            }
        }

        private void PrintModTileNames(string modName)
        {
            if (modName == null || modName.Length == 0)
                return;

            if (ModLoader.TryGetMod(modName, out Mod mod))
            {
                foreach (ModTile tile in mod.GetContent<ModTile>())
                {
                    if (Main.tileSolid[tile.Type])
                    {
                        ChangedSpecialMod.Instance.Logger.Info($"{tile.Name}, {tile.Type}");
                    }
                }
            }
        }

        private void DumpChatKeywords()
        {
            var npc = Main.npc.FirstOrDefault(x => x.active);
            if (npc == null)
                return;
            var str = "";
            var keywords = NPCChatTagSystem.GetChatKeyWords(npc);
            foreach (var keyword in keywords )
            {

                if (keyword.Key != null)
                    str += keyword.Key;
                if (keyword.Value != null && keyword.Value != string.Empty)
                {
                    str += "|" + keyword.Value;
                }
                str += ", ";
            }

            var logger = ChangedSpecialMod.Instance.Logger;
            logger.Info("Dumping chat keywords:");
            logger.Info(str);
        }

        private void SayTileUnderPlayer(Player player)
        {
            var pos = player.Center.ToTileCoordinates();

            for (var y = pos.Y; y < pos.Y + 20; y++)
            {
                var tile = Framing.GetTileSafely(pos.X, y);
                if (tile.HasTile)
                {
                    Main.NewText($"tiletype under player: {tile.TileType}");
                    return;
                }
            }
        }

        private void GetNearestPainting(Player player)
        {
            var pos = player.Center.ToTileCoordinates();
            var paintingName = ChangedUtils.GetNearestPaintingName(pos.X, pos.Y);

            if (paintingName != null)
            {
                Main.NewText($"nearest painting: {paintingName}");
            }
        }

        private void MakeTownNPCsBlink()
        {
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                var npc = Main.npc[i];
                if (npc == null || !npc.active || npc.aiStyle != NPCAIStyleID.Passive)
                    continue;

                // Makes all town npcs blink
                npc.ai[0] = 2;
                npc.ai[1] = 45 * Main.rand.Next(1, 2);
                npc.ai[2] = 0;
                npc.ai[3] = 0;

                npc.localAI[0] = 0;
                npc.localAI[1] = 0;
                npc.localAI[2] = 0;
                npc.localAI[3] = 0;

            }
        }
    }
}