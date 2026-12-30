using ChangedSpecialMod.Content.Items.Food;
using ChangedSpecialMod.Content.Items.Placeable.Crystals;
using ChangedSpecialMod.Content.NPCs;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ChangedSpecialMod.Content.Items.Summons
{
    public class SummonCrystalDragon : ModItem
    {
        public override void SetDefaults()
        {
            Item.value = Item.buyPrice(0, 1, 0, 0);
            Item.rare = ItemRarityID.Blue;
            Item.useAnimation = 10;
            Item.useTime = 10;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = false;
        }

        public override bool? UseItem(Player player)
        {
            int bossType = ModContent.NPCType<CrystalDragonBoss>();

            if (NPC.AnyNPCs(bossType))
                return true;

            SoundEngine.PlaySound(SoundID.Roar, player.Center);
            NPC.SpawnOnPlayer(player.whoAmI, bossType);
            return true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.Bone, 20)
                .AddIngredient(ModContent.ItemType<BlackGoo>(), 10)
                .AddIngredient(ModContent.ItemType<CrystalGreen>(), 5)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}