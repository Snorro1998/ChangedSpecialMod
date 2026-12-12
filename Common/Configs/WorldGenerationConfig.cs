using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace ChangedSpecialMod.Common.Configs
{
    public sealed class WorldGenerationConfig : ModConfig
    {
        public static WorldGenerationConfig Instance;
        public override void OnLoaded()
        {
            Instance = this;
        }

        public override ConfigScope Mode => ConfigScope.ServerSide;

        [Header("WorldGenerationSteps")]
        [DefaultValue(true)]
        public bool WorldGenStepSurfaceLabs { get; set; }

        [DefaultValue(true)]
        public bool WorldGenStepLatexCaves { get; set; }

        [DefaultValue(true)]
        public bool WorldGenStepOrangeShrine { get; set; }

        [DefaultValue(true)]
        public bool WorldGenStepUndergroundLab { get; set; }

        [DefaultValue(false)]
        public bool ForceLastGenerationPass { get; set; }

        [Header("WorldGeneration")]
        [DefaultValue(true)]
        public bool CustomWorldNames { get; set; }

        [Range(0, 20)]
        [DefaultValue(1)]
        public int NumberOfLabs { get; set; }

        [Range(4, 15)]
        [DefaultValue(4)]
        public int MaximumFloors { get; set; }

        [Range(5, 8)]
        [DefaultValue(5)]
        public int MaximumRoomsHorizontal { get; set; }

        [DefaultValue(true)]
        public bool LatexSpread { get; set; }

        [Range(1, 30)]
        [DefaultValue(6)]
        public int LatexSpreadChance { get; set; }
    }
}
