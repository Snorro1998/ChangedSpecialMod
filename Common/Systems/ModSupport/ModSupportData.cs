using ChangedSpecialMod.Content.NPCs;
using ChangedSpecialMod.Utilities;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ModLoader;

namespace ChangedSpecialMod.Common.Systems.ModSupport
{
    public enum ItemSellCondition
    {
        None,
        HardMode,
        DownedAnyMech,
        DownedPlantera,
        DownedGolem
    }

    public enum ItemCategory
    {
        None,
        Fruit,
        Herb,
        Seeds,
        Book
    }

    public class ExternalModItem
    {
        public int itemId = -1;
        public ItemCategory category = ItemCategory.None;
        public ItemSellCondition shopSellCondition = ItemSellCondition.None;

        public ExternalModItem(int itemId, ItemCategory category = ItemCategory.None, ItemSellCondition shopSellCondition = ItemSellCondition.None)
        {
            this.itemId = itemId;
            this.category = category;
            this.shopSellCondition = shopSellCondition;
        }

        public bool CanBeSold()
        {
            switch (shopSellCondition)
            {
                default:
                    return false;
                case ItemSellCondition.None:
                    return true;
                case ItemSellCondition.DownedAnyMech:
                    return NPC.downedMechBossAny;
                case ItemSellCondition.DownedPlantera:
                    return NPC.downedPlantBoss;
                case ItemSellCondition.DownedGolem:
                    return NPC.downedGolemBoss;
            }
        }
    }

    public class ModSupportData
    {
        public Mod mod = null;
        public string modName = "UnknownMod";

        public WorldPass VanillaPassAfterBiomeGeneration = WorldPass.SurfaceOreandStone;
        public string highestWorldGenPassName = null;

        // Tiles
        public List<int> tilesAvoidedByWorldGen = new List<int>();
        public List<int> tilesBiome = new List<int>();
        public List<int> tilesBlackSpawn = new List<int>();
        public List<int> tilesWhiteSpawn = new List<int>();

        // Items
        public Dictionary<string, ExternalModItem> items = new Dictionary<string, ExternalModItem>();

        // IDs
        public Dictionary<string, int> tileTypes = new Dictionary<string, int>();
        public Dictionary<string, int> townNPCIds = new Dictionary<string, int>();
        public Dictionary<string, int> NPCIds = new Dictionary<string, int>();
        public Dictionary<string, int> projectileTypes = new Dictionary<string, int>();

        public DownedBossObjectList bossProgressionList;

        // Dialogue
        public List<DialogueElement> dialoguePrototype = new List<DialogueElement>();

        public bool isActive => mod != null;

        public ModSupportData(Mod mod, string modName)
        {
            this.mod = mod;
            this.modName = modName;
        }

        public virtual void Init() { }

        public virtual void PostSetupContent(log4net.ILog log)
        {
            if (mod == null)
                return;

            AddTownNPCs();
            AddTiles();
            AddItemsFruit();
            AddItemsHerb();
            AddItemsSeed();
        }

        public virtual void AddTownNPCs() { }
        public virtual void AddTiles() { }
        public virtual void AddItems() { }
        public virtual void AddItemsFruit() { }
        public virtual void AddItemsHerb() { }
        public virtual void AddItemsSeed() { }
        public virtual void AddChatKeywords(NPC npc) { }

        public int GetTileType(string tileName)
        {
            if (tileTypes.ContainsKey(tileName))
                return tileTypes[tileName];
            return -1;
        }

        public bool PlayerHasProjectile(Player player, string projectileName, int? ai1 = null)
        {
            var projectileID = -1;
            if (projectileTypes != null && projectileTypes.ContainsKey(projectileName))
                projectileID = projectileTypes[projectileName];
            
            if (projectileID == -1)
                return false;

            var projectiles = Main.projectile.Where(x => x.active && x.type == projectileID && x.owner == player.whoAmI).ToList();
            
            if (projectiles.Any())
            {
                if (ai1 != null)
                    return projectiles.Any(x => x.ai[1] == ai1);
                return true;
            }

            return false;
        }

        public void AddTileType(string name, bool avoidedByWorldGen = false, bool isBiomeTile = false, bool blackSpawn = false, bool whiteSpawn = false)
        {
            if (tileTypes == null)
                tileTypes = new Dictionary<string, int>();

            if (mod == null || tileTypes.ContainsKey(name))
                return;

            if (mod.TryFind(name, out ModTile modTile))
            {
                var tileType = modTile.Type;
                tileTypes.Add(name, tileType);
                ChangedSets.IsFromOtherMod[tileType] = true;
                if (avoidedByWorldGen)
                    tilesAvoidedByWorldGen.Add(tileType);
                if (isBiomeTile)
                    tilesBiome.Add(tileType);
                if (blackSpawn)
                    ChangedSets.ValidSpawnTileForBlackLatex[tileType] = true;
                if (whiteSpawn)
                    ChangedSets.ValidSpawnTileForWhiteLatex[tileType] = true;
            }
        }

        public void AddTownNPC(string internalName, string localizationName)
        {
            if (townNPCIds == null)
                townNPCIds = new Dictionary<string, int>();

            if (mod == null || townNPCIds.ContainsKey(localizationName))
                return;

            if (mod.TryFind(internalName, out ModNPC modNPC))
            {
                var npcType = modNPC.Type;
                townNPCIds.Add(localizationName, npcType);
            }
        }

        public void AddNPC(string internalName, string localizationName, bool isBlack = false, bool isWhite = false)
        {
            if (NPCIds == null)
                NPCIds = new Dictionary<string, int>();

            if (mod == null || NPCIds.ContainsKey(internalName))
                return;

            if (mod.TryFind(internalName, out ModNPC modNPC))
            {
                var npcType = modNPC.Type;
                NPCIds.Add(localizationName, npcType);
                
                if (isBlack)
                {
                    ModSupportSystem.BlackNPCFromOtherMods.Add(npcType);
                    ChangedSets.BlackFromOtherMod[npcType] = true;
                }

                if (isWhite)
                {
                    ModSupportSystem.WhiteNPCFromOtherMods.Add(npcType);
                    ChangedSets.WhiteFromOtherMod[npcType] = true;
                }
            }
        }

        public void AddProjectile(string name)
        {
            if (projectileTypes == null)
                projectileTypes = new Dictionary<string, int>();

            if (mod == null || projectileTypes.ContainsKey(name))
                return;

            if (mod.TryFind(name, out ModProjectile modProjectile))
            {
                var projectileType = modProjectile.Type;
                projectileTypes.Add(name, projectileType);
            }
        }

        public void AddItem(string name, ItemCategory itemCategory = ItemCategory.None, ItemSellCondition shopSellCondition = ItemSellCondition.None)
        {
            if (mod == null)
                return;

            if (items == null)
                items = new Dictionary<string, ExternalModItem>();

            if (items.ContainsKey(name))
                return;

            if (mod.TryFind(name, out ModItem modItem))
            {
                var itemEntry = new ExternalModItem(modItem.Type, itemCategory, shopSellCondition);
                items.Add(name, itemEntry);
            }
        }

        public void AddItemFruit(string name, ItemSellCondition shopSellCondition = ItemSellCondition.None)
        {
            AddItem(name, ItemCategory.Fruit, shopSellCondition);
        }

        public void AddItemHerb(string name, ItemSellCondition shopSellCondition = ItemSellCondition.None)
        {
            AddItem(name, ItemCategory.Herb, shopSellCondition);
        }

        public void AddItemSeed(string name, ItemSellCondition shopSellCondition = ItemSellCondition.None)
        {
            AddItem(name, ItemCategory.Seeds, shopSellCondition);
        }

        public void AddItemBook(string name, ItemSellCondition shopSellCondition = ItemSellCondition.None)
        {
            AddItem(name, ItemCategory.Book, shopSellCondition);
        }

        public bool ShouldAvoidTileType(int tileType)
        {
            return tilesAvoidedByWorldGen.Contains(tileType);
        }

        public List<int> GetItemIdsInCategory(ItemCategory itemCategory)
        {
            var result = new List<int>();

            if (items != null && items.Count > 0)
            {
                result = items.Values.Where(x => x.CanBeSold() && 
                x.category == itemCategory).Select(x => x.itemId).ToList();
            }

            return result;
        }
    }
}
