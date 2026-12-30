using ChangedSpecialMod.Content.NPCs;
using log4net;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Terraria;
using Terraria.ModLoader;

namespace ChangedSpecialMod.Common.Systems.ModSupport
{
    public class ModSupportShanHai : ModSupportData
    {
        public ModSupportShanHai(Mod mod, string modName) : base(mod, modName) { }

        public override void PostSetupContent(ILog log)
        {
            if (mod == null)
                return;

            AddProjectile("TamedBeastMinionProj");
        }

        public override void AddChatKeywords(NPC npc)
        {
			var beastName = GetTamedBeastName(Main.LocalPlayer);
			if (beastName == null)
				return;

            NPCChatTagSystem.AddIf(true, "ModShanHaiPlayerHasBeast", string.Empty);
            NPCChatTagSystem.AddIf(true, $"ModShanHaiPlayerHasBeast{beastName}", string.Empty);
        }

        public string GetTamedBeastName(Player player)
        {
			var kind = GetTamedBeastID(player);

			var dict = new Dictionary<int, string>()
			{
				{ 0, "Huan" },
				{ 1, "GuDiao" },
				{ 2, "NineTailedFox" },
				{ 3, "Kui" },
				{ 4, "ZhuYan" },
				{ 5, "FeiYi" },
				{ 6, "FeiFei" },
				{ 7, "ErShu" },
				{ 8, "LiLi" },
				{ 9, "ZhuBird" },
				{ 10, "Jiao" },
				{ 11, "XuanGui" },
				{ 12, "QingqiuFox" },
				{ 13, "ScarletFox" },
				{ 30, "Mengji" },	// Snep
			};

			if (!dict.ContainsKey(kind))
				return null;

			return dict[kind];

			/*	
	ThunderFrog,
	MingShe,
	Lushu,
	Chenghuang,
	Goushe,
	Bifang,
	Tianhu,
	Leishou,
	Zheng,
	Fuzhu,
	Fei,
	Zhuhuai,
	Huoshu,
	Bo,
	Chiru,
	TianGou,
	
	Qinyuan,
	Wuzhiqi,
	ShadowHound,
	SunCrow,
	FloodSnake,
	FloodWing,
	FloodCarp
				*/
        }

        public int GetTamedBeastID(Player player)
        {
            if (projectileTypes == null || !projectileTypes.ContainsKey("TamedBeastMinionProj"))
                return -1;

            var projectileID = projectileTypes["TamedBeastMinionProj"];
            var projectile = Main.projectile.FirstOrDefault(x => x.active && x.type == projectileID && x.owner == player.whoAmI);

            if (projectile == null)
                return -1;

            var kindProperty = projectile.ModProjectile?.GetType().GetProperty(
                "Kind",
                BindingFlags.Instance |
                BindingFlags.NonPublic |
                BindingFlags.Public
            );

            if (kindProperty != null)
            {
                var kind = kindProperty.GetValue(projectile.ModProjectile);
                if (kind != null)
                    return (int)kind;
            }

            return -1;
        }
    }
}
