using ChangedSpecialMod.Content.Items.Placeable.Ores;
using ChangedSpecialMod.Content.Tiles.CraftingStations;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ChangedSpecialMod.Content.Items.Material
{
    public class ElastiteRoll : ModItem
    {
        public override void SetDefaults()
        {
            Item.value = Item.buyPrice(0, 0, 2, 0);
            Item.rare = ItemRarityID.Blue;
            Item.maxStack = 9999;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<ElastiteBlock>(), 3)
                .AddTile(ModContent.TileType<Press>())
                .Register();
        }
    }
}
