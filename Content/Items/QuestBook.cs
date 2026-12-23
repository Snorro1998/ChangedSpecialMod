using ChangedSpecialMod.Common.Systems;
using ChangedSpecialMod.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ChangedSpecialMod.Content.Items
{
    public class QuestBook : ModItem
    {
        private string textureName = "QuestBook";
        private bool isKidsBook = false;

        public override void SetDefaults()
        {
            Item.value = Item.buyPrice(0, 0, 10, 0);
            Item.rare = ItemRarityID.Green;

            var bookName = BookQuestSystem.GetBookName();
            if (bookName.Contains("[k]"))
            {
                bookName = bookName.Replace("[k]", "");
                isKidsBook = true;
            }

            Item.SetNameOverride(bookName);
            textureName = ChangedUtils.Choose("QuestBook", "QuestBook1", "QuestBook2", "QuestBook3", "QuestBook4");
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            var itemName = Item.Name.ToLower();
            string extraLine = null;
            if (itemName.Contains("in love") && itemName.Contains("puro"))
                extraLine = "Puro is VERY interested in this";
            else if (itemName.Contains("boyfriend") && itemName.Contains("puro"))
                extraLine = "Puro is VERY interested in this";
            else if (itemName.Contains("cola trinken und"))
                extraLine = "JIPPIEEEEEEEEE!";
            //else if (itemName.Contains("hulk hogan"))
            //    extraLine = "BROTHER!";
            else if (itemName.Contains("michael jackson"))
                extraLine = "HEE! HEE!";
            //else if (itemName.Contains("michael afton"))
            //    extraLine = "I always come back!";

            if (isKidsBook)
            {
                extraLine = "Human, I think I am too old for this book.";
            }

            if (extraLine != null)
                tooltips.Add(new(Mod, "ChangedExtraTooltip", extraLine));
        }

        public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            try
            {
                Texture2D texture = ChangedSpecialMod.Instance.Assets.Request<Texture2D>($"Content/Items/{textureName}").Value;
                var itemFrame = texture.Frame();
                spriteBatch.Draw(texture, position, itemFrame, Color.White, 0f, origin, scale, SpriteEffects.None, 0);
                return false;
            }
            catch
            {
                return base.PreDrawInInventory(spriteBatch, position, frame, drawColor, itemColor, origin, scale);
            }
        }

        public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
        {
            try
            {
                Texture2D texture = ChangedSpecialMod.Instance.Assets.Request<Texture2D>($"Content/Items/{textureName}").Value;
                var itemFrame = texture.Frame();

                Vector2 drawOrigin = itemFrame.Size() / 2f;
                Vector2 drawPosition = Item.Bottom - Main.screenPosition - new Vector2(0, drawOrigin.Y);

                spriteBatch.Draw(
                    texture,
                    drawPosition,
                    null,
                    lightColor,
                    rotation,
                    drawOrigin,
                    scale,
                    SpriteEffects.None,
                    0f
                );

                return false;
            }
            catch
            {
                return base.PreDrawInWorld(spriteBatch, lightColor, alphaColor, ref rotation, ref scale, whoAmI);
            }
        }
    }
}
