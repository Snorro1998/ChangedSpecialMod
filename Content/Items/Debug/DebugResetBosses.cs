using ChangedSpecialMod.Common.Systems;
using ChangedSpecialMod.Content.Projectiles;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ChangedSpecialMod.Content.Items.Debug
{
    public class DebugResetBosses : ModItem
    {
        public override void SetDefaults()
        {
            Item.value = Item.buyPrice(0, 1, 0, 0);
            Item.rare = ItemRarityID.Blue;
            Item.useAnimation = 10;
            Item.useTime = 10;
            Item.useStyle = ItemUseStyleID.HoldUp;
        }

        public override bool? UseItem(Player player)
        {
            Main.NewText(Language.GetTextValue("Mods.ChangedSpecialMod.Messages.BossProgressionReset"));
            DownedBossSystem.DownedWhiteTail = false;
            DownedBossSystem.DownedWolfKing = false;
            DownedBossSystem.DownedBehemoth = false;
            DownedBossSystem.DownedCrystalDragon = false;
            return true;
        }
    }
}