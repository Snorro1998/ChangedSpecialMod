using Terraria.ID;
using Terraria.ModLoader;

namespace ChangedSpecialMod.Common
{
    [ReinitializeDuringResizeArrays]
    public class ChangedSets : ModSystem
    {
        internal static SetFactory NPCFactory = new(NPCLoader.NPCCount, "ChangedNPCs");
        internal static SetFactory TileFactory = new(TileLoader.TileCount, "ChangedTiles");
        internal static SetFactory WallFactory = new(WallLoader.WallCount, "ChangedWalls");

        #region NPCs
        public static bool[] BlackFromOtherMod = NPCFactory.CreateBoolSet(false);
        public static bool[] WhiteFromOtherMod = NPCFactory.CreateBoolSet(false);
        public static bool[] CanSpawnInOtherMods = NPCFactory.CreateBoolSet(false);
        public static bool[] IsDrunk = NPCFactory.CreateBoolSet(false);

        /// <summary> If this NPC can meow when hurt or killed. </summary>
        public static bool[] CanMeowOnHurt = NPCFactory.CreateBoolSet(false);

        /// <summary> If there can only be 1 of this NPC at any time. </summary>
        public static bool[] NoDupes = NPCFactory.CreateBoolSet(false);

        /// <summary> What the NPC can evolve into by merging with one of his kind. </summary>
        public static int[] EvolveType = NPCFactory.CreateIntSet(NPCID.None);
        #endregion

        #region Tiles
        public static bool[] IsFromOtherMod = TileFactory.CreateBoolSet(false);
        public static bool[] ValidSpawnTileForBlackLatex = TileFactory.CreateBoolSet(false);
        public static bool[] ValidSpawnTileForWhiteLatex = TileFactory.CreateBoolSet(false);
        #endregion

        #region Walls
        public static bool[] IsUndergroundLabWall = WallFactory.CreateBoolSet(false);
        #endregion
    }
}
