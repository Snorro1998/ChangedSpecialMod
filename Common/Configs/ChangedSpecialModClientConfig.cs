using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace ChangedSpecialMod.Common.Configs
{
    public sealed class ChangedSpecialModClientConfig : ModConfig
    {
        public static ChangedSpecialModClientConfig Instance;
        public override void OnLoaded()
        {
            Instance = this;
        }

        public override ConfigScope Mode => ConfigScope.ClientSide;

        [Header("Audio")]
        [DefaultValue(true)]
        public bool TransfurSound { get; set; }

        [DefaultValue(true)]
        public bool WhipCrackSound { get; set; }

        [DefaultValue(true)]
        public bool SlipSound { get; set; }

        [DefaultValue(false)]
        public bool ShortMusic { get; set; }

        //[DefaultValue(false)]
        //public bool ReverbSoundsInCave { get; set; }

        [Header("Npc")]
        [DefaultValue(true)]
        public bool NPCsCanUseChangedEmotes { get; set; }

        [DefaultValue(true)]
        public bool ExtraDialogue { get; set; }

        [DefaultValue(true)]
        public bool DialoguePortraits { get; set; }
        
        [DefaultValue(false)]
        public bool MonstersCanWearHats { get; set; }

        [Header("Transfur")]
        //[DefaultValue(false)]
        //public bool NPCsCanTransfurPlayer { get; set; }

        [DefaultValue(false)]
        public bool CustomHealthBar { get; set; }

        //[Header("Evolution")]
        //[DefaultValue(true)]
        //public bool Evolution { get; set; }
        //[DefaultValue(false)]
        //public bool EvolutionSize { get; set; }

        [Header("Visuals")]
        [DefaultValue(false)]
        public bool RetroVisualsTiles { get; set; }
        public bool RetroVisualsNPCs { get; set; }

        [Header("Misc")]
        [DefaultValue(false)]
        public bool Holidays { get; set; }
        [DefaultValue(true)]
        public bool CustomDryadWorldStatus { get; set; }
        //[DefaultValue(false)]
        //public bool DebugItems { get; set; }
    }
}
