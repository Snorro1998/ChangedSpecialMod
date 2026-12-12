using ChangedSpecialMod.Assets;
using ChangedSpecialMod.Content.NPCs;
using Terraria.ModLoader;

namespace ChangedSpecialMod.Content.Scenes
{
    public class CrystalDragonMusicScene : BaseMusicSceneEffect
    {
        public override SceneEffectPriority Priority => SceneEffectPriority.BossHigh;
        public override int NPCType => ModContent.NPCType<CrystalDragonBoss>();

        public override string SceneMusic => Sounds.MusicCrystalDragon;
    }
}
