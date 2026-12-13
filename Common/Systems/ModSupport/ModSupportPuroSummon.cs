using log4net;
using Terraria;
using Terraria.ModLoader;

namespace ChangedSpecialMod.Common.Systems.ModSupport
{
    // PuroCompanion. It is called Rocket's summons now (and now it's called Rocketerraria)
    public class ModSupportPuroSummon : ModSupportData
    {
        public ModSupportPuroSummon(Mod mod, string modName) : base(mod, modName) { }

        public override void PostSetupContent(ILog log)
        {
            if (mod == null)
                return;

            AddTownNPC("DrK", "PuroCompanionDrK"); //NPCDrK
            AddNPC("LatexLeaper", "PuroCompanionLatexLeaper", true);
            AddNPC("LatexCeilingHunter", "PuroCompanionLatexCeilingHunter", true);
            AddNPC("CrystalBurrower", "PuroCompanionCrystalBurrower", false, true);
            AddNPC("PolymerSpitter", "PuroCompanionPolymerSpitter", false, true);

            // Structure tiles. The first one is the Changed lab.
            // This is currently the only tile from another mod that black latecis can spawn on
            // These tiles do not exist as classes and are added dynamically using BranchTerrainTile.
            // I have never seen another mod doing this.
            AddTileType("CampaignTerrain0", true, false, true, false);
            AddTileType("CampaignTerrain1", true, false);
            AddTileType("CampaignTerrain2", true, false);
            AddTileType("CampaignTerrain3", true, false);

            AddProjectile("PuroMinion");
            AddProjectile("HellMinion");
            var b = Main.remixWorld;
        }

        public override void AddChatKeywords()
        {
            // Player has Puro as a companion
            // Puro can say things like: I didn't know I had a twin brother
            NPCChatTagSystem.AddIf(PlayerHasPuroSummon(Main.LocalPlayer), "PuroCompanionModPlayerHasPuro", string.Empty);
            NPCChatTagSystem.AddIf(PlayerHasLoonaSummon(Main.LocalPlayer), "PuroCompanionModPlayerHasLoona", string.Empty);
        }

        public bool PlayerHasPuroSummon(Player player)
        {
            return PlayerHasProjectile(player, "PuroMinion");
        }

        public bool PlayerHasLoonaSummon(Player player)
        {
            return PlayerHasProjectile(player, "HellMinion", 6);
        }
    }
}
