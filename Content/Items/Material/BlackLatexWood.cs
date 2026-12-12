using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ChangedSpecialMod.Content.Items.Material
{
    public class BlackLatexWood : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 100;
            //ItemID.Sets.ShimmerTransformToItem[base.Type] = 9;
        }

        public override void SetDefaults()
        {
            //Item.DefaultToPlaceableTile(ModContent.TileType<YewWood>());
            Item.width = 20;
            Item.height = 20;
            Item.value = Item.sellPrice(0, 1, 0, 10);
            Item.maxStack = 9999;
            Item.rare = ItemRarityID.Blue;
        }
    }
}
