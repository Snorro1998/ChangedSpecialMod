using Terraria;
using Terraria.ModLoader;

namespace ChangedSpecialMod.Common.Systems.ModSupport
{
    public class ModSupportLoonaNPC : ModSupportData
    {
        public ModSupportLoonaNPC(Mod mod, string modName) : base(mod, modName) { }

        public override void AddTownNPCs()
        {
            AddTownNPC("Loona", "LoonaNPCLoona");
        }

        public override void AddTiles()
        {
            AddTileType("CuadroLoonaTile");
        }

        public override void AddChatKeywords()
        {
            // If the giant painting where the viewer is
            // leashed by Loon has been placed anywhere in the world
            // Dr K will mock you about it
            // Puro will just wonder what she is doing
            // Prototype is silly and will just say Loona :3
            var leashPaintingTileType = GetTileType("CuadroLoonaTile");
            if (leashPaintingTileType != -1)
            {
                for (int x = 0; x < Main.maxTilesX; x += 15)
                {
                    for (int y = 0; y < Main.maxTilesY; y += 24)
                    {
                        var tile = Framing.GetTileSafely(x, y);
                        if (tile.HasTile && tile.TileType == leashPaintingTileType)
                        {
                            NPCChatTagSystem.AddIf(true, "LoonaLeashPaintingPlaced", string.Empty);
                            x = Main.maxTilesX;
                            y = Main.maxTilesY;
                            break;
                        }
                    }
                }
            }
        }
    }
}
