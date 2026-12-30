using log4net;
using Terraria;
using Terraria.ModLoader;
using System.Collections.Generic;
using ChangedSpecialMod.Content.NPCs;

namespace ChangedSpecialMod.Common.Systems.ModSupport
{
    public class ModSupportLoonaNPC : ModSupportData
    {
        public ModSupportLoonaNPC(Mod mod, string modName) : base(mod, modName) { }

        public override void PostSetupContent(ILog log)
        {
            if (mod == null)
                return;

            AddTownNPC("Loona", "LoonaNPCLoona");
            AddTileType("CuadroLoonaTile");             // Leash painting
            AddTileType("CuadroBeelzebubTile");         // Beelzebub painting

            /*
            dialoguePrototype = new List<DialogueElement>()
            {
                new DialogueElement("ModLoonaNPC.LeashPaintingPlaced"),
                new DialogueElement("ModLoonaNPC.BeelzebubPaintingPlaced"),
                new DialogueElement("ModLoonaNPC.LoonaPresentAndLoonaCompanion"),
            };
            */
        }

        public override void AddChatKeywords(NPC npc)
        {
            var pos = npc.Center.ToTileCoordinates();
            var xRange = 100;
            var yRange = 100;

            // If the giant painting where the viewer is
            // leashed by Loona has been placed anywhere in the world
            // Dr K will mock you about it
            // Puro will just wonder what she is doing
            // Prototype is silly and will just say Big Loona :3
            var paintingTileType = GetTileType("CuadroLoonaTile");
            if (paintingTileType != -1)
            {
                for (int x = pos.X - xRange; x < pos.X + xRange; x += 15)
                {
                    for (int y = pos.Y - yRange; y < pos.Y + yRange; y += 24)
                    {
                        var tile = Framing.GetTileSafely(x, y);
                        if (tile.HasTile && tile.TileType == paintingTileType)
                        {
                            NPCChatTagSystem.AddIf(true, "LoonaLeashPaintingPlaced", string.Empty);
                            NPCChatTagSystem.AddIf(true, "LoonaNPCNearLoonaLeashPainting", string.Empty);
                            x = pos.X + xRange;
                            y = pos.Y + yRange;
                        }
                    }
                }
            }

            paintingTileType = GetTileType("CuadroBeelzebubTile");
            if (paintingTileType != -1)
            {
                for (int x = pos.X - xRange; x < pos.X + xRange; x += 30)
                {
                    for (int y = pos.Y - yRange; y < pos.Y + yRange; y += 20)
                    {
                        var tile = Framing.GetTileSafely(x, y);
                        if (tile.HasTile && tile.TileType == paintingTileType)
                        {
                            NPCChatTagSystem.AddIf(true, "NearPaintingBeelzebub", string.Empty);
                            NPCChatTagSystem.AddIf(true, "LoonaNPCNearBeelzebubPainting", string.Empty);
                            x = pos.X + xRange;
                            y = pos.Y + yRange;
                        }
                    }
                }
            }
        }
    }
}
