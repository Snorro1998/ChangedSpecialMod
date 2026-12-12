using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace ChangedSpecialMod.Common.Configs
{
    public sealed class NPCSpawningConfig : ModConfig
    {
        public static NPCSpawningConfig Instance;
        public override void OnLoaded()
        {
            Instance = this;
        }

        public override ConfigScope Mode => ConfigScope.ServerSide;

        [Header("Spawning")]
        [DefaultValue(true)]
        public bool NaturalBossSpawns { get; set; }

        [DefaultValue(true)]
        public bool SpawnNPCsInExternalBiomes { get; set; }

        [DefaultValue(true)]
        public bool SpawnExternalNPCsInBiomes { get; set; }

        [Header("Evolution")]
        [DefaultValue(true)]
        public bool Evolution { get; set; }
        [DefaultValue(false)]
        public bool EvolutionSize { get; set; }

        [Header("Shops")]
        [DefaultValue(true)]
        public bool SellFruitsAndHerbs { get; set; }
        [DefaultValue(false)]
        public bool SellFireworks { get; set; }
        [DefaultValue(false)]
        public bool SellDebugItems { get; set; }

        [Header("Transfur")]
        [DefaultValue(false)]
        public bool NPCsCanTransfurPlayer { get; set; }
    }
}
