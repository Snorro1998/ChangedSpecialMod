using ChangedSpecialMod.Common.Configs;
using ChangedSpecialMod.Common.Systems;
using ChangedSpecialMod.Common.Systems.ModSupport;
using ChangedSpecialMod.Common.WorldGeneration;
using ChangedSpecialMod.Content.Items;
using ChangedSpecialMod.Content.Items.Food;
using ChangedSpecialMod.Content.Liquids;
using ChangedSpecialMod.Content.NPCs;
using ChangedSpecialMod.Content.Tiles;
using ChangedSpecialMod.Content.Tiles.Furniture;
using ChangedSpecialMod.Content.Tiles.Furniture.Paintings;
using ChangedSpecialMod.Content.Walls.Latex.Black;
using ChangedSpecialMod.Content.Walls.Latex.White;
using ModLiquidLib.ModLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace ChangedSpecialMod.Utilities
{
    public static class WorldGenerator
    {
        public static int RoomWidthMin = 11;
        public static int RoomWidthMax = 21;
        public static int RoomHeightMin = 9;
        public static int RoomHeightMax = 15;

        private static int[] globalWallDecorations = new int[]
        {
            // Paintings
            ModContent.TileType<Painting1>(),
            ModContent.TileType<Painting2>(),
            ModContent.TileType<Painting3>(),
            ModContent.TileType<Painting4>(),
            ModContent.TileType<Painting5>(), 
            ModContent.TileType<Painting8>(),
            ModContent.TileType<Painting9>(),
            ModContent.TileType<Painting10>(),
            ModContent.TileType<Painting11>(),
            ModContent.TileType<Painting16>(),
            ModContent.TileType<Painting17>(),

            // Pictures
            ModContent.TileType<Pictures1>(),
            ModContent.TileType<Pictures2>(),
            ModContent.TileType<Pictures3>(),
            ModContent.TileType<Pictures4>(),
            ModContent.TileType<Pictures5>(),
            ModContent.TileType<Pictures6>(),

            // Others
            ModContent.TileType<IrisScanner>(),
            ModContent.TileType<DocumentPaper>(),
        };

        private static int[] globalWallDecorationsDrunk = new int[]
        {
            // Paintings
            ModContent.TileType<Painting5>(),       // Laughing
            ModContent.TileType<Painting7>(),       // Cuddly
            ModContent.TileType<DrunkPainting1>(),  // Puro closeup
            ModContent.TileType<DrunkPainting2>(),  // Shark derp
            ModContent.TileType<DrunkPainting3>(),  // Squid Dog derp
            ModContent.TileType<DrunkPainting4>(),  // Puro derp
            ModContent.TileType<DrunkPainting5>(),  // Puro with oranges
            ModContent.TileType<DrunkPainting6>(),  // Citrus Stonks

            // Pictures
            ModContent.TileType<Pictures1>(),
        };

        private static Room[] globalRooms = new Room[]
        {
            new RoomLibrary(),
            new RoomLab(),
            new RoomGreenhouse(),
            new RoomToy(),
            new RoomBathroom()
        };

        private static Room[] globalRoomsLow = new Room[]
        {
            new RoomGenerator(),
            new RoomGas(),
        };

        // Shuffled versions of the global arrays
        private static int[] wallDecorations = new int[] { };
        private static int[] wallDecorationsDrunk = new int[] { };
        public static Room[] Rooms = new Room[] { };
        public static Room[] RoomsLow = new Room[] { };

        public static int WallDecorationIndex = 0;
        public static int RoomIndex = 0;
        public static int RoomIndexLow = 0;

        // Shuffle the global arrays based on the seed when generating a new world
        public static void OnGenerateNewWorld()
        {
            WallDecorationIndex = 0;
            RoomIndex = 0;
            RoomIndexLow = 0;

            wallDecorations = (int[])globalWallDecorations.Clone();
            wallDecorations = wallDecorations.ToList().OrderBy(_ => ChangedUtils.WorldGenRandNext(0, Int32.MaxValue)).ToArray();
            
            wallDecorationsDrunk = (int[])globalWallDecorationsDrunk.Clone();
            wallDecorationsDrunk = wallDecorationsDrunk.ToList().OrderBy(_ => ChangedUtils.WorldGenRandNext(0, Int32.MaxValue)).ToArray();

            Rooms = (Room[])globalRooms.Clone();
            Rooms = Rooms.ToList().OrderBy(_ => ChangedUtils.WorldGenRandNext(0, Int32.MaxValue)).ToArray();

            RoomsLow = (Room[])globalRoomsLow.Clone();
            RoomsLow = RoomsLow.ToList().OrderBy(_ => ChangedUtils.WorldGenRandNext(0, Int32.MaxValue)).ToArray();
        }

        public static void GrowCrystal(int i, int j, GooType gooType)
        {
            var options = new List<int> { ModContent.TileType<CrystalGreen>(), ModContent.TileType<CrystalRed>() };
            if (gooType == GooType.White)
                options = new List<int> { ModContent.TileType<CrystalWhite>(), ModContent.TileType<PillarWhite>() };

            var tileType = Utils.SelectRandom(Main.rand, options.ToArray());

            var topLeftTile = Framing.GetTileSafely(i - 1, j - 1);
            var topMiddleTile = Framing.GetTileSafely(i, j - 1);
            var topRightTile = Framing.GetTileSafely(i + 1, j - 1);

            if (!topLeftTile.HasTile && !topMiddleTile.HasTile && !topRightTile.HasTile)
            {
                ChangedUtils.PlaceRandomTile(i, j, tileType);
            }
        }

        public static void Corrupt(int i, int j, GooType gooType)
        {
            var shouldSpread = WorldGenerationConfig.Instance.LatexSpread && Main.rand.Next(WorldGenerationConfig.Instance.LatexSpreadChance) == 0;
            var journeyModWorldSpreadDisabled = CreativePowerManager.Instance.GetPower<CreativePowers.StopBiomeSpreadPower>().Enabled;
            
            if (journeyModWorldSpreadDisabled || !Main.hardMode || !shouldSpread)
                return;

            var spreadRange = 3;
            var possibleTilesX = new List<int>();
            var possibleTilesY = new List<int>();
            var possibleTileConversionType = new List<int>();

            var possibleWallsX = new List<int>();
            var possibleWallsY = new List<int>();
            var possibleWallConversionType = new List<int>();

            for (var y = j - spreadRange; y < j + spreadRange; y++)
            {
                for (var x = i - spreadRange; x < i + spreadRange; x++)
                {
                    if (!WorldGen.InWorld(x, j))
                        return;

                    Tile target = Main.tile[x, y];
                    if (target == null)
                        return;

                    var conversionType = -1;
                    conversionType = GetTileType(target, gooType, true);

                    if (conversionType != -1)
                    {
                        possibleTilesX.Add(x);
                        possibleTilesY.Add(y);
                        possibleTileConversionType.Add(conversionType);
                    }

                    var conversionTypeWall = -1;
                    conversionTypeWall = GetWallType(target, gooType, true);

                    if (conversionTypeWall != -1)
                    {
                        possibleWallsX.Add(x);
                        possibleWallsY.Add(y);
                        possibleWallConversionType.Add(conversionTypeWall);
                    }
                }
            }

            if (possibleTilesX.Any())
            {
                var index = ChangedUtils.MainRandNext(0, possibleTilesX.Count);
                var targetX = possibleTilesX[index];
                var targetY = possibleTilesY[index];
                var conversionType = possibleTileConversionType[index];
                Main.tile[targetX, targetY].TileType = (ushort)conversionType;
                WorldGen.SquareTileFrame(targetX, targetY);
            }

            if (possibleWallsX.Any())
            {
                var index = ChangedUtils.MainRandNext(0, possibleWallsX.Count);
                var targetX = possibleWallsX[index];
                var targetY = possibleWallsY[index];
                var conversionType = possibleWallConversionType[index];
                Main.tile[targetX, targetY].WallType = (ushort)conversionType;
                WorldGen.SquareWallFrame(targetX, targetY);
            }
        }

        public static void DestroyChestAtPosition(int x, int y)
        {
            if (!WorldGen.InWorld(x, y))
                return;

            var tile = Main.tile[x, y];
            if (tile == null || !tile.HasTile)
                return;

            (int xTop, int yTop) = TileObjectData.TopLeft(x, y);

            var chestId = Chest.FindChest(xTop, yTop);
            if (chestId != -1)
                Chest.DestroyChestDirect(xTop, yTop, chestId);
        }

        public static void FloodRoom(int xPos, int yPos, int width, int height)
        {
            var left = xPos + 1;
            var right = xPos + width - 2;
            var top = yPos + 1;
            var bottom = yPos + height - 1;
            var nWaterfalls = ChangedUtils.WorldGenRandNext(1, 4);

            // Add waterfalls along the wall
            for (var i = 0; i < nWaterfalls; i++)
            {
                var x = ChangedUtils.WorldGenRandNext(left, right + 1);
                for (var y = top; y < bottom; y++)
                {
                    WorldGen.KillWall(x, y);
                    WorldGen.PlaceWall(x, y, WallID.Waterfall, true);
                }
            }

            // Fill the bottom 3 blocks with water
            for (var y = bottom; y > bottom - 3; y--)
            {
                for (var x = xPos + 1; x < xPos + width - 1; x++)
                {
                    WorldGen.PlaceLiquid(x, y, (byte)LiquidID.Water, 255);
                }
            }
        }

        public static void MakeBox(int xPos, int yPos, int width, int height, int tType, int wType, byte tPaint = PaintID.None, byte wPaint = PaintID.None, bool hasRoomBelow = false, bool hasRoomRight = false, bool leftSideOpen = false)
        {
            var bottom = yPos + height - 1;

            var xLeftWall = xPos + 1;
            var xRightWall = xPos + width - 1;
            if (hasRoomRight)
                xRightWall++;
            var yBottomWall = yPos + height - 1;
            if (hasRoomBelow)
                yBottomWall++;

            var blockRemoveX = xPos + 1;
            var blockRemoveY = yPos + 1;

            for (var y = yPos; y < yPos + height; y++)
            {
                for (var x = xPos; x < xPos + width; x++)
                {
                    if (x >= xLeftWall && x < xRightWall && y > yPos && y < bottom)
                    {
                        WorldGen.KillWall(x, y);
                        WorldGen.PlaceWall(x, y, wType, true);
                        if (wPaint != PaintID.None)
                        {
                            var tile = Main.tile[x, y];
                            tile.WallColor = wPaint;
                        }
                    }

                    /*
                    // Remove wall from the room to the left
                    if (leftSideOpen && x == xPos && y > yPos && y < bottom)
                    {
                        DestroyChestAtPosition(x, y);
                        WorldGen.KillTile(x, y);
                    }
                    */

                    // Remove right wall (tiles) from the room to the left
                    if (leftSideOpen && x == xPos && y > yPos && y < bottom)
                    {
                        DestroyChestAtPosition(x, y);
                        WorldGen.KillTile(x, y);
                    }

                    // Place tiles at the edge of the room
                    else if (x == xPos || x == xPos + width - 1 || y == yPos || y == yPos + height - 1)
                    {
                        WorldGen.PlaceTile(x, y, tType, true);
                    }
                }
            }
        }

        public static void MakeBoxOld(int xPos, int yPos, int width, int height, int tType, int wType, byte tPaint = PaintID.None, byte wPaint = PaintID.None, bool leftSideOpen = false, bool isLeft = false, bool isTop = false)
        {
            var right = xPos + width - 1;
            var bottom = yPos + height - 1;

            var xLeftWall = xPos + 1;
            if (leftSideOpen) xLeftWall--;

            var blockRemoveX = xPos + 1;
            var blockRemoveY = yPos + 1;

            for (var y = yPos; y < yPos + height; y++)
            {
                for (var x = xPos; x < xPos + width; x++)
                {
                    if (x >= xLeftWall && x < right && y > yPos && y < bottom)
                    {
                        WorldGen.KillWall(x, y);
                        WorldGen.PlaceWall(x, y, wType, true);
                        if (wPaint != PaintID.None)
                        {
                            var tile = Main.tile[x, y];
                            tile.WallColor = wPaint;
                        }
                    }

                    // Remove wall from the room to the left
                    if (leftSideOpen && x == xPos && y > yPos && y < bottom)
                    {
                        DestroyChestAtPosition(x, y);
                        WorldGen.KillTile(x, y);
                    }

                    else if (!((x > xPos && x < right) && (y > yPos && y < bottom)))
                    {
                        WorldGen.PlaceTile(x, y, tType, true);
                    }
                }
            }
        }

        public static void AddWire(int xPos, int yPos, int width, int height, bool addSwitch = false)
        {
            var right = xPos + width - 1;
            var bottom = yPos + height - 1;

            for (var y = yPos; y < yPos + height; y++)
            {
                for (var x = xPos; x < xPos + width; x++)
                {
                    if (y == yPos || x == xPos + width / 2)
                    {
                        var tile = Main.tile[x, y];
                        // Placewire makes it go brrrrrrrrrrt
                        tile.RedWire = true;
                        //WorldGen.PlaceWire(x, y);
                    }

                    // Wire for the switch
                    if (addSwitch)
                    {
                        if (x > xPos + 1 && x < right - 1 && y == bottom - 3)
                        {
                            var tile = Main.tile[x, y];
                            // Placewire makes it go brrrrrrrrrrt
                            tile.RedWire = true;
                            //WorldGen.PlaceWire(x, y);
                        }
                    }
                }
            }

            // The switch itself
            if (addSwitch)
            {
                var x = ChangedUtils.WorldGenRandNext(xPos + 2, right - 2);
                WorldGen.PlaceTile(x, bottom - 3, TileID.Switches, true, true);
            }
        }

        public static void AddDoors(int xPos, int yPos, int width, int height, bool closed = false)
        {
            var left = xPos;
            var right = xPos + width - 1;
            var bottom = yPos + height - 1;

            var doorClosed = ModContent.TileType<LabDoorClosed>();
            var doorOpen = ModContent.TileType<LabDoorOpen>();
            var doorType = ChangedUtils.Choose(doorClosed, doorOpen);
            if (closed) doorType = doorClosed;

            // Check if there is a left door and add one if there isn't
            if (Main.tile[left, bottom - 3].TileType != doorClosed &&
                Main.tile[left, bottom - 3].TileType != doorOpen)
            {
                DestroyChestAtPosition(left, bottom - 1);
                WorldGen.KillTile(left, bottom - 1, false, false, true);
                DestroyChestAtPosition(left, bottom - 2);
                WorldGen.KillTile(left, bottom - 2, false, false, true);
                DestroyChestAtPosition(left, bottom - 3);
                WorldGen.KillTile(left, bottom - 3, false, false, true);
                WorldGen.PlaceTile(left, bottom - 3, doorType, true, true);
            }

            // Check if there is a right door and add one if there isn't
            if (Main.tile[right, bottom - 3].TileType != doorClosed &&
                Main.tile[right, bottom - 3].TileType != doorOpen)
            {
                DestroyChestAtPosition(right, bottom - 1);
                WorldGen.KillTile(right, bottom - 1, false, false, true);
                DestroyChestAtPosition(right, bottom - 2);
                WorldGen.KillTile(right, bottom - 2, false, false, true);
                DestroyChestAtPosition(right, bottom - 3);
                WorldGen.KillTile(right, bottom - 3, false, false, true);
                WorldGen.PlaceTile(right, bottom - 3, doorType, true, true);
            }
        }

        public static void AddPainting(int xCur, int w, int yCur, int h)
        {
            var ww = xCur + 2;
            var tmp = new List<int>();
            for (var j = xCur + 2; j < xCur + w - 3; j++)
            {
                tmp.Add(j);
            }
            
            var xPositions = tmp.OrderBy(_ => ChangedUtils.WorldGenRandNext(0, Int32.MaxValue)).ToArray();
            var decorList = !Main.drunkWorld ? wallDecorations : wallDecorationsDrunk;

            for (var x = 0; x < xPositions.Length; x++)
            {
                var xPos = xPositions[x];

                var decor = decorList[WallDecorationIndex % decorList.Length];
                WorldGen.PlaceTile(xPos, yCur + h - 5, decor, true, true, -1, 0);
                // Successfully placed
                if (Main.tile[xPos, yCur + h - 5].TileType == decor)
                {
                    // This code sets a default value for the sign, this is not typical and can be removed from normal sign tiles.
                    int signId = Sign.ReadSign(xPos, yCur + h - 5, true);
                    if (signId != -1)
                    {
                        var options = new string[]
                        {
                            Language.GetTextValue("Mods.ChangedSpecialMod.Tiles.DocumentPaper.SignText1"),
                            Language.GetTextValue("Mods.ChangedSpecialMod.Tiles.DocumentPaper.SignText2")
                        };

                        string txt = Utils.SelectRandom(WorldGen.genRand, options);
                        Sign.TextSign(signId, txt);
                    }

                    WallDecorationIndex++;
                    break;
                }
            }
        }

        public static void AddFans(int xCur, int w, int yCur, int h)
        {
            var ww = xCur + 2;
            var tmp = new List<int>();
            for (var j = xCur + 2; j < xCur + w - 3; j++)
            {
                tmp.Add(j);
            }

            var right = xCur + w - 1;
            var bottom = yCur + h - 1;

            var xPositions = tmp.OrderBy(_ => ChangedUtils.WorldGenRandNext(0, Int32.MaxValue)).ToArray();
            var placedAnything = false;

            for (var x = 0; x < xPositions.Length; x++)
            {
                var xPos = xPositions[x];

                var decor = ModContent.TileType<Fan>();
                WorldGen.PlaceTile(xPos, yCur + h - 5, decor, true, true, -1, 0);
                // Successfully placed
                if (Main.tile[xPos, yCur + h - 5].TileType == decor)
                {
                    placedAnything = true;
                    break;
                }
            }

            if (placedAnything)
            {
                for (var x = xCur + 2; x < right - 1; x++)
                {
                    var tile = Main.tile[x, yCur + h - 5];
                    // Placewire makes it go brrrrrrrrrrt
                    tile.RedWire = true;
                    //WorldGen.PlaceWire(x, yCur + h - 5);
                }
            }
        }

        public static bool ForceSingleDecor(Room room, int xStart, int roomWidth, int yCur, int h, int decor)
        {
            var placedAnything = false;
            
            for (int j = 2; j < 10; j++)
            {
                for (var i = 0; i < 20; i++)
                {
                    var xPos = ChangedUtils.WorldGenRandNext(xStart + 3, xStart + roomWidth - 3);
                    var nStyles = ChangedUtils.GetNumberOfStylesPerItem(decor);
                    var style = ChangedUtils.WorldGenRandNext(0, nStyles);

                    var placementResult = WorldGen.PlaceObject(xPos, yCur + h - j, decor, true, style, 1, -1, ChangedUtils.WorldGenRandNext(1, 3));
                    if (!placedAnything)
                        placedAnything = placementResult;
                    if (placedAnything)
                        goto GetOut1;

                }
            }
            GetOut1:

            return placedAnything;
        }

        public static bool AddDecor(Room room, int xStart, int roomWidth, int yCur, int h)
        {
            if (room.Decor == null) return true;
            var placedAnything = false;
            var xCurrent = xStart + 3;
            for (var i = 0; i < 20; i++)
            {
                if (xCurrent > xStart + roomWidth - 3) 
                    break;

                var decor = room.GetDecor();
                var nStyles = ChangedUtils.GetNumberOfStylesPerItem(decor);
                var style = ChangedUtils.WorldGenRandNext(0, nStyles);
                var placementResult = WorldGen.PlaceObject(xCurrent, yCur + h - 2, decor, true, style, 1, -1, ChangedUtils.WorldGenRandNext(1, 3));
                if (!placedAnything) 
                    placedAnything = placementResult;
                xCurrent += ChangedUtils.WorldGenRandNext(3, 7);
            }
            return placedAnything;
        }

        // Add chests to labs so they can't be destroyed by meteors
        public static void AddChest(int xStart, int roomWidth, int yCur, int h)
        {
            var ww = xStart + 2;
            var tmp = new List<int>();
            for (var j = xStart + 2; j < xStart + roomWidth - 3; j++)
            {
                tmp.Add(j);
            }

            var xPositions = tmp.OrderBy(_ => ChangedUtils.WorldGenRandNext(0, Int32.MaxValue)).ToArray();
            var decor = ModContent.TileType<PackingBox>();

            for (var x = 0; x < xPositions.Length; x++)
            {
                var xPos = xPositions[x];
                var chestIndex = WorldGen.PlaceChest(xPos, yCur + h - 2, (ushort)decor, false, 0);
                
                if (chestIndex >= 0)
                {
                    var chest = Main.chest[chestIndex];
                    FillChest(chest);
                    break;
                }
            }
        }

        public static void PlaceDocumentPaper(int x, int y, string signText = "SignText1")
        {
            var tileType = ModContent.TileType<DocumentPaper>();
            WorldGen.PlaceTile(x, y, tileType, true);
            var placed = Main.tile[x, y].TileType == ModContent.TileType<DocumentPaper>();
            if (placed)
            {
                var topLeft = TileObjectData.TopLeft(x, y);
                int signId = Sign.ReadSign(x, y, true);
                if (signId != -1)
                {
                    var txt = Language.GetTextValue($"Mods.ChangedSpecialMod.Tiles.DocumentPaper.{signText}");
                    Sign.TextSign(signId, txt);
                }
            }
        }

        public static void AddToPool(ref List<int> items, ref List<int> itemAmounts, int item, int chance, int amountMin, int amountMax, bool inverse = false)
        {
            if (WorldGen.genRand.NextBool(chance) && !inverse)
            {
                items.Add(item);
                itemAmounts.Add(WorldGen.genRand.Next(amountMin, amountMax + 1));
            }
        }

        public static void AddRandomToPool(ref List<int> items, ref List<int> itemAmounts, int[] options, int chance, int amountMin, int amountMax, bool inverse = false)
        {
            if (WorldGen.genRand.NextBool(chance) && !inverse)
            {
                items.Add(Utils.SelectRandom(WorldGen.genRand, options));
                itemAmounts.Add(WorldGen.genRand.Next(amountMin, amountMax));
            }
        }

        public static void FillChest(Chest chest)
        {
            var items = new List<int>();
            var itemAmounts = new List<int>();

            var primaryItems = new List<int>()
            {
                ItemID.Spear,
                ItemID.Blowpipe,
                ItemID.WoodenBoomerang,
                ItemID.Aglet,
                ItemID.ClimbingClaws,
                ItemID.Umbrella,
                ItemID.CordageGuide,
                ItemID.WandofSparking,
                ItemID.Radar,
                ItemID.PortableStool
            };

            items.Add(Utils.SelectRandom(WorldGen.genRand, primaryItems.ToArray()));
            itemAmounts.Add(1);

            AddToPool(ref items, ref itemAmounts, ItemID.Glowstick, 6, 40, 75);
            AddToPool(ref items, ref itemAmounts, ItemID.ThrowingKnife, 6, 150, 300);
            AddToPool(ref items, ref itemAmounts, ItemID.HerbBag, 6, 1, 4);
            AddToPool(ref items, ref itemAmounts, ItemID.CanOfWorms, 4, 1, 4);
            AddToPool(ref items, ref itemAmounts, ItemID.Grenade, 3, 3, 5);
            
            // Bars
            AddRandomToPool(ref items, ref itemAmounts, new int[] { ItemID.CopperBar, ItemID.TinBar }, 2, 3, 10);
            AddRandomToPool(ref items, ref itemAmounts, new int[] { ItemID.IronBar, ItemID.LeadBar }, 2, 3, 10);

            AddToPool(ref items, ref itemAmounts, ModContent.ItemType<Orange>(), 1, 1, 4);

            AddToPool(ref items, ref itemAmounts, ItemID.Rope, 2, 50, 100);
            AddRandomToPool(ref items, ref itemAmounts, new int[] { ItemID.WoodenArrow, ItemID.Shuriken }, 3, 25, 50, true);
            
            // Potions
            AddToPool(ref items, ref itemAmounts, ItemID.LesserHealingPotion, 2, 3, 5);
            AddToPool(ref items, ref itemAmounts, ItemID.RecallPotion, 3, 3, 5);
            AddRandomToPool(ref items, ref itemAmounts, new int[] 
            { 
                ItemID.IronskinPotion, ItemID.ShinePotion, ItemID.NightOwlPotion, 
                ItemID.SwiftnessPotion, ItemID.MiningPotion, ItemID.BuilderPotion 
            }, 3, 1, 2, true);

            AddRandomToPool(ref items, ref itemAmounts, new int[] { ModContent.ItemType<BlackGoo>(), ModContent.ItemType<WhiteGoo>() }, 1, 10, 30);

            AddRandomToPool(ref items, ref itemAmounts, new int[] { ItemID.Torch, ItemID.Bottle }, 2, 10, 20);
            AddToPool(ref items, ref itemAmounts, ItemID.SilverCoin, 2, 10, 29);
            AddToPool(ref items, ref itemAmounts, ItemID.Wood, 2, 50, 99);

            for (int i = 0; i < items.Count; i++)
            {
                if (i >= Chest.maxItems)
                    break;

                var itemType = items[i];
                var amount = itemAmounts[i];
                chest.item[i].SetDefaults(itemType, false);
                chest.item[i].stack = amount;
            }
        }

        private static int GetWallTypeBlackLatex(Tile tile)
        {
            int wallType = -1;

            switch (tile.WallType)
            {
                case WallID.DirtUnsafe:
                    wallType = ModContent.WallType<BlackLatexDirtWallUnsafe>();
                    break;
                case WallID.DirtUnsafe1:
                    wallType = ModContent.WallType<BlackLatexDirtWallUnsafe1>();
                    break;
                case WallID.DirtUnsafe2:
                    wallType = ModContent.WallType<BlackLatexDirtWallUnsafe2>();
                    break;
                case WallID.Cave6Unsafe:
                    wallType = ModContent.WallType<BlackLatexCave6WallUnsafe>();
                    break;

                case WallID.MudUnsafe:
                    wallType = ModContent.WallType<BlackLatexMudWallUnsafe>();
                    break;

                case WallID.Stone:
                    wallType = ModContent.WallType<BlackLatexStoneWall>();
                    break;

                case WallID.Sandstone:
                    wallType = ModContent.WallType<BlackLatexSandstoneWall>();
                    break;

                case WallID.GrassUnsafe:
                    wallType = ModContent.WallType<BlackLatexGrassWallUnsafe>();
                    break;
                case WallID.FlowerUnsafe:
                    wallType = ModContent.WallType<BlackLatexFlowerWallUnsafe>();
                    break;

                case WallID.SnowWallUnsafe:
                    wallType = ModContent.WallType<BlackLatexSnowWallUnsafe>();
                    break;
                case WallID.IceUnsafe:
                    wallType = ModContent.WallType<BlackLatexIceWallUnsafe>();
                    break;

                default:
                    break;
            }

            return wallType;
        }

        private static int GetWallTypeWhiteLatex(Tile tile)
        {
            int wallType = -1;

            switch (tile.WallType)
            {
                case WallID.DirtUnsafe:
                    wallType = ModContent.WallType<WhiteLatexDirtWallUnsafe>();
                    break;
                case WallID.DirtUnsafe1:
                    wallType = ModContent.WallType<WhiteLatexDirtWallUnsafe1>();
                    break;
                case WallID.DirtUnsafe2:
                    wallType = ModContent.WallType<WhiteLatexDirtWallUnsafe2>();
                    break;
                case WallID.Cave6Unsafe:
                    wallType = ModContent.WallType<WhiteLatexCave6WallUnsafe>();
                    break;

                case WallID.MudUnsafe:
                    wallType = ModContent.WallType<WhiteLatexMudWallUnsafe>();
                    break;

                case WallID.Stone:
                    wallType = ModContent.WallType<WhiteLatexStoneWall>();
                    break;

                case WallID.Sandstone:
                    wallType = ModContent.WallType<WhiteLatexSandstoneWall>();
                    break;

                case WallID.GrassUnsafe:
                    wallType = ModContent.WallType<WhiteLatexGrassWallUnsafe>();
                    break;
                case WallID.FlowerUnsafe:
                    wallType = ModContent.WallType<WhiteLatexFlowerWallUnsafe>();
                    break;

                case WallID.SnowWallUnsafe:
                    wallType = ModContent.WallType<WhiteLatexSnowWallUnsafe>();
                    break;
                case WallID.IceUnsafe:
                    wallType = ModContent.WallType<WhiteLatexIceWallUnsafe>();
                    break;

                default:
                    break;
            }

            return wallType;
        }

        private static int GetTileTypeDryDirt(Tile tile)
        {
            int tileType = -1;

            switch (tile.TileType)
            {
                case TileID.Grass:
                case TileID.JungleGrass:
                case TileID.CorruptGrass:
                case TileID.CrimsonGrass:
                    tileType = ModContent.TileType<DryDirtGrassTile>();
                    break;

                case TileID.Sand:
                case TileID.Dirt:
                case TileID.ClayBlock:

                // Desert
                case TileID.HardenedSand:

                // Corruption
                case TileID.Ebonsand:
                case TileID.Ebonstone:

                // Crimson
                case TileID.Crimsand:
                case TileID.Crimstone:

                // Jungle
                case TileID.Mud:

                // Snow
                case TileID.SnowBlock:
                case TileID.IceBlock:
                    tileType = ModContent.TileType<DryDirt>();
                    break;
                default:
                    break;
            }

            return tileType;
        }

        public static int GetTileType(Tile tile, GooType gooType, bool onlySpread = false)
        {
            if (tile == null || !tile.HasTile)
                return -1;

            // If not during worldgen, only allow a few types
            if (onlySpread)
            {
                switch (tile.TileType)
                {
                    case TileID.Grass:
                    case TileID.JungleGrass:
                    case TileID.Dirt:
                    case TileID.Mud:
                    case TileID.Sand:
                    case TileID.HardenedSand:
                    case TileID.Sandstone:
                    case TileID.Stone:
                    case TileID.SnowBlock:
                    case TileID.IceBlock:
                    //case TileID.LivingWood:
                        break;
                    default:
                        return -1;
                }
            }

            if (gooType == GooType.Black)
                return BiomeConversionSystem.GetInfectedBlockType(tile.TileType, GooType.Black, !onlySpread);
            else if (gooType == GooType.White)
                return BiomeConversionSystem.GetInfectedBlockType(tile.TileType, GooType.White, !onlySpread);
            else if (gooType == GooType.None)
                return GetTileTypeDryDirt(tile);
            return -1;
        }

        public static int GetWallType(Tile tile, GooType gooType, bool onlySpread = false)
        {
            if (tile == null)
                return -1;

            if (gooType == GooType.Black)
                return GetWallTypeBlackLatex(tile);
            else if (gooType == GooType.White)
                return GetWallTypeWhiteLatex(tile);

            return -1;
        }

        public static int GetLiquidType(GooType gooType)
        {
            var result = -1;

            try
            {
                if (ModSupportSystem.IsModActive(ModTitles.ModLiquidLib))
                {
                    result = GetLiquidTypeModLiquid(gooType);
                }
            }
            catch (Exception ex)
            {
                // Log it, and just carry on.
                ChangedSpecialMod.Instance.Logger.Error($"Error getting liquidType from ModLiquidLibrary: {ex.Message}");
            }

            return result;
        }


        [JITWhenModsEnabled("ModLiquidLib")]
        public static int GetLiquidTypeModLiquid(GooType gooType)
        {
            var result = -1;

            if (gooType == GooType.Black)
                result = LiquidLoader.LiquidType<BlackLatexLiquid>(); 
            else if (gooType == GooType.White)
                result = LiquidLoader.LiquidType<WhiteLatexLiquid>();

            result = Math.Clamp(result, LiquidID.Water, LiquidLoader.LiquidCount - 1);
            return result;
        }

        public static void CreateLatexBiome(int xPos, int yPos, int width, int height, int xPadding = 100, int yPadding = 50, LabType labType = LabType.CityRuins)
        {
            int distFallOff = 10;

            var left = xPos - xPadding;
            var top = yPos - yPadding;
            var right = left + width + 2 * xPadding;
            var bottom = top + height + yPadding;

            // Ellipse center
            double centerX = (left + right) / 2.0;
            double centerY = (top + bottom) / 2.0;

            // Radii
            double radiusX = (right - left) / 2.0;
            double radiusY = (bottom - top) / 2.0;

            var replaceLiquidID = -1;

            if (ModSupportSystem.IsModActive(ModTitles.ModLiquidLib))
            {
                var gooType = GooType.Black;
                if (labType == LabType.White)
                    gooType = GooType.White;
                replaceLiquidID = GetLiquidType(gooType);
            }

            HashSet<int> labWallTypes = new HashSet<int>
            {
                WallID.LeadBrick,
                WallID.Glass,
                WallID.Planked,
                WallID.SquigglesWallpaper,
                WallID.Slime,
                WallID.GrayBrick,
                WallID.Wood,
                WallID.Waterfall
            };

            for (var x = left; x < right; x++)
            {
                for (var y = top; y < bottom; y++)
                {
                    // Normalize position inside ellipse
                    double dx = (x - centerX) / radiusX;
                    double dy = (y - centerY) / radiusY;

                    double distance = dx * dx + dy * dy;
                    if (distance > 1.0)
                        continue;

                    // Distance from ellipse edge in tiles
                    double edgeDistance = (1.0 - distance) * Math.Min(radiusX, radiusY);

                    // Normalize falloff (0 at edge -> 1 inside)
                    double falloffFactor = Math.Clamp(edgeDistance / distFallOff, 0.0, 1.0);

                    // Convert to integer chance
                    var chance = (int)(falloffFactor * distFallOff);

                    if (chance <= 0)
                        continue;

                    if (ChangedUtils.WorldGenRandNext(0, distFallOff - chance) != 0)
                        continue;

                    var tile = Main.tile[x, y];
                    GooType gooType = GooType.None;
                    if (labType == LabType.Black)
                        gooType = GooType.Black;
                    else if (labType == LabType.White)
                        gooType = GooType.White;              
                    var tileType = GetTileType(tile, gooType);
                    var wallType = GetWallType(tile, gooType);

                    var isInsideLab = labWallTypes.Contains(tile.WallType);
                    if (replaceLiquidID != -1 && !isInsideLab && tile.LiquidAmount > 0 && tile.LiquidType == LiquidID.Water || tile.LiquidType == LiquidID.Lava)
                    {
                        tile.LiquidType = (ushort)replaceLiquidID;
                    }

                    if (tileType != -1)
                        tile.TileType = (ushort)tileType;

                    if (wallType != -1)
                        tile.WallType = (ushort)wallType;
                }
            }
        }
    }
}
