// Modified for the VoreWar mercenary-company conversion.
// 2026-11-28: Choose initial allied positions by short walkable routes around obstacles.
// 2026-11-20: Use compact deployments and validate connected, unoccupied fallback tiles.
// 2026-11-03: Remove permanently retired identity branches/entries while preserving shared behavior (spec 21).
// See CHANGES.md and License.txt for GPL-3.0 terms.
using System;
using System.Collections.Generic;
using System.Linq;
using TacticalBuildings;
using TacticalDecorations;
using UnityEngine;

class TacticalMapGenerator
{
    enum TerrainType
    {
        Grass,
        Snow,
        Forest,
        Desert,
        Volcanic,
        Beach,
        Swamp,
    }

    TerrainType terrainType;
    TacticalTileType defaultType;
    Village village;

    int attempt;
    int maxAttempts;
    bool wasWiped;

    bool[,] connectedGoodTiles;
    bool[,] blockedTile;

    public TacticalMapGenerator(StrategicTileType stratTiletype, Village village)
    {
        this.village = village;

        if (stratTiletype == StrategicTileType.forest)
        {
            terrainType = TerrainType.Forest;
            defaultType = TacticalTileType.greengrass;
        }
        else if (village == null && (stratTiletype == StrategicTileType.snow || stratTiletype == StrategicTileType.snowHills || stratTiletype == StrategicTileType.fieldSnow))
        {
            terrainType = TerrainType.Snow;
            defaultType = (TacticalTileType)400;
        }
        else if (stratTiletype == StrategicTileType.desert || stratTiletype == StrategicTileType.sandHills || stratTiletype == StrategicTileType.fieldDesert)
        {
            terrainType = TerrainType.Desert;
            defaultType = TacticalTileType.RockOverSand;
        }
        else if (stratTiletype == StrategicTileType.volcanic || stratTiletype == StrategicTileType.ashen || stratTiletype == StrategicTileType.ashenHills || stratTiletype == StrategicTileType.fieldAshen)
        {
            terrainType = TerrainType.Volcanic;
            defaultType = TacticalTileType.VolcanicOverGravel;
        }
        else if (stratTiletype == StrategicTileType.shallowWater || stratTiletype == StrategicTileType.fieldSmallIslands || stratTiletype == StrategicTileType.smallIslands)
        {
            terrainType = TerrainType.Beach;
            defaultType = (TacticalTileType)600;
        }
        else if (stratTiletype == StrategicTileType.swamp || stratTiletype == StrategicTileType.drySwamp)
        {
            terrainType = TerrainType.Swamp;
            defaultType = (TacticalTileType)700;
        }
        else
        {
            terrainType = TerrainType.Grass;
            defaultType = TacticalTileType.greengrass;
        }
    }

    internal TacticalTileType[,] GenMap(bool wall)
    {
        List<TacticalBuilding> buildings = new List<TacticalBuilding>();
        int centerY = Config.TacticalSizeY / 2;
        int HalfX = Config.TacticalSizeX / 2;
        maxAttempts = 5;
        if (centerY < 14)
            maxAttempts = 10;
        TacticalTileType[,] tiles;
        int[,] decTilesUsed = new int[Config.TacticalSizeX, Config.TacticalSizeY];
        List<DecorationStorage> placedDecorations = new List<DecorationStorage>();

        blockedTile = new bool[Config.TacticalSizeX, Config.TacticalSizeY];


        he_seed = new Vector2(UnityEngine.Random.Range(0, 200), UnityEngine.Random.Range(0, 200));

        tiles = new TacticalTileType[Config.TacticalSizeX, Config.TacticalSizeY];
        connectedGoodTiles = new bool[Config.TacticalSizeX, Config.TacticalSizeY];
        MakeArrays();
        if (terrainType == TerrainType.Snow)
        {
            for (int i = 0; i < Config.TacticalSizeX; i++)
            {
                for (int j = 0; j < Config.TacticalSizeY; j++)
                {

                    tiles[i, j] = defaultType;

                    if (State.Rand.Next(6) == 0 && decTilesUsed[i, j] == 0)
                    {
                        TacticalDecoration decoration;
                        TacDecType decType;
                        if (Config.WinterActive())
                        {
                            int rand = State.Rand.Next(TacticalDecorationList.HolidaySnowEnvironment.Length);
                            if (rand == 4 || rand == 12 || rand == 13) //Make the bears and hidden behind rocks rare
                                rand = State.Rand.Next(TacticalDecorationList.HolidaySnowEnvironment.Length);
                            decType = TacticalDecorationList.HolidaySnowEnvironment[rand];
                            decoration = TacticalDecorationList.DecDict[decType];
                            TryToPlaceDecoration(i, j, decoration, decType);
                        }
                        else
                        {
                            int rand = State.Rand.Next(TacticalDecorationList.SnowEnvironment.Length);
                            if (rand == 4) //Make the bears rare
                                rand = State.Rand.Next(TacticalDecorationList.SnowEnvironment.Length);
                            decType = TacticalDecorationList.SnowEnvironment[rand];
                            decoration = TacticalDecorationList.DecDict[decType];
                            TryToPlaceDecoration(i, j, decoration, decType);
                        }

                    }

                }
            }
        }
        else if (terrainType == TerrainType.Desert)
        {
            for (int i = 0; i < Config.TacticalSizeX; i++)
            {
                for (int j = 0; j < Config.TacticalSizeY; j++)
                {

                    if (he_array[i, j] < Config.TacticalWaterValue - (0.01f * attempt))
                        tiles[i, j] = TacticalTileType.RockOverTar;
                    else if (he_array[i, j] < .65f)
                        tiles[i, j] = TacticalTileType.RockOverSand;
                    else
                        tiles[i, j] = (TacticalTileType)201;

                    if (tiles[i, j] != TacticalTileType.RockOverTar && State.Rand.Next(6) == 0 && decTilesUsed[i, j] == 0)
                    {
                        TacticalDecoration decoration;
                        TacDecType decType;
                        if (State.Rand.Next(3) == 0)
                            decType = TacticalDecorationList.Cactus[State.Rand.Next(TacticalDecorationList.Cactus.Length)];
                        else if (State.Rand.Next(2) == 0)
                            decType = TacticalDecorationList.Rocks[State.Rand.Next(TacticalDecorationList.Rocks.Length)];
                        else
                            decType = TacticalDecorationList.Bones[State.Rand.Next(TacticalDecorationList.Bones.Length)];
                        decoration = TacticalDecorationList.DecDict[decType];
                        if (j > Config.TacticalSizeY / 2 || village == null)
                            TryToPlaceDecoration(i, j, decoration, decType);
                        else
                        {
                            if (State.Rand.Next(3) == 0)
                                TryToPlaceDecoration(i, j, decoration, decType);
                        }
                    }

                }
            }
            if (village != null)
            {
                PlaceRowOfBuildings(tiles, buildings, HalfX - 2, Config.TacticalSizeY / 4 + 1, -1);
                PlaceRowOfBuildings(tiles, buildings, HalfX - 2, Config.TacticalSizeY / 4 - 2, -1);
                PlaceRowOfBuildings(tiles, buildings, HalfX + 1, Config.TacticalSizeY / 4 + 1, 1);
                PlaceRowOfBuildings(tiles, buildings, HalfX + 1, Config.TacticalSizeY / 4 - 2, 1);
            }
        }
        else if (terrainType == TerrainType.Volcanic)
        {
            for (int i = 0; i < Config.TacticalSizeX; i++)
            {
                for (int j = 0; j < Config.TacticalSizeY; j++)
                {

                    if (he_array[i, j] < Config.TacticalWaterValue - (0.01f * attempt))
                        tiles[i, j] = TacticalTileType.VolcanicOverLava;
                    else if (he_array[i, j] < .5f)
                        tiles[i, j] = TacticalTileType.VolcanicOverGravel;
                    else
                        tiles[i, j] = (TacticalTileType)501;

                    if (tiles[i, j] != TacticalTileType.VolcanicOverLava && State.Rand.Next(6) == 0 && decTilesUsed[i, j] == 0)
                    {
                        TacticalDecoration decoration;
                        TacDecType decType;
                        if (State.Rand.Next(3) == 0)
                            decType = TacticalDecorationList.VolcanicMagmaRocks[State.Rand.Next(TacticalDecorationList.Cactus.Length)];
                        else if (State.Rand.Next(2) == 0)
                            decType = TacticalDecorationList.VolcanicRocks[State.Rand.Next(TacticalDecorationList.Rocks.Length)];
                        else
                            decType = TacticalDecorationList.CharredBones[State.Rand.Next(TacticalDecorationList.Bones.Length)];
                        decoration = TacticalDecorationList.DecDict[decType];
                        if (j > Config.TacticalSizeY / 2 || village == null)
                            TryToPlaceDecoration(i, j, decoration, decType);
                        else
                        {
                            if (State.Rand.Next(3) == 0)
                                TryToPlaceDecoration(i, j, decoration, decType);
                        }
                    }

                }
            }
            if (village != null)
            {
                PlaceRowOfBuildings(tiles, buildings, HalfX - 2, Config.TacticalSizeY / 4 + 1, -1);
                PlaceRowOfBuildings(tiles, buildings, HalfX - 2, Config.TacticalSizeY / 4 - 2, -1);
                PlaceRowOfBuildings(tiles, buildings, HalfX + 1, Config.TacticalSizeY / 4 + 1, 1);
                PlaceRowOfBuildings(tiles, buildings, HalfX + 1, Config.TacticalSizeY / 4 - 2, 1);
            }
        }
        else if (terrainType == TerrainType.Beach)
        {
            if (village != null)
            {
                for (int i = 0; i < Config.TacticalSizeX; i++)
                {
                    for (int j = 0; j < centerY; j++)
                    {
                        tiles[i, j] = RandomBeach(i, j);
                    }
                }
                PlaceRowOfBuildings(tiles, buildings, HalfX - 2, Config.TacticalSizeY / 4 + 1, -1);
                PlaceRowOfBuildings(tiles, buildings, HalfX - 2, Config.TacticalSizeY / 4 - 2, -1);
                PlaceRowOfBuildings(tiles, buildings, HalfX + 1, Config.TacticalSizeY / 4 + 1, 1);
                PlaceRowOfBuildings(tiles, buildings, HalfX + 1, Config.TacticalSizeY / 4 - 2, 1);

                for (int i = 0; i < Config.TacticalSizeX; i++)
                {
                    for (int j = 0; j < centerY; j++)
                    {
                        if (State.Rand.Next(3) == 0)
                            PlaceBeachDecoration(i, j);
                    }
                }

            }
            else
            {
                for (int i = 0; i < Config.TacticalSizeX; i++)
                {
                    for (int j = 0; j < centerY; j++)
                    {
                        tiles[i, j] = RandomBeach(i, j);
                        PlaceBeachDecoration(i, j);
                    }

                }
            }

            for (int i = 0; i < Config.TacticalSizeX; i++)
            {
                for (int j = centerY; j < Config.TacticalSizeY; j++)
                {
                    tiles[i, j] = RandomBeach(i, j);
                    PlaceBeachDecoration(i, j);
                }
            }
        }
        else if (terrainType == TerrainType.Swamp)
        {
            if (village != null)
            {
                for (int i = 0; i < Config.TacticalSizeX; i++)
                {
                    for (int j = 0; j < centerY; j++)
                    {
                        tiles[i, j] = RandomSwamp(i, j);
                    }
                }
                PlaceRowOfBuildings(tiles, buildings, HalfX - 2, Config.TacticalSizeY / 4 + 1, -1);
                PlaceRowOfBuildings(tiles, buildings, HalfX - 2, Config.TacticalSizeY / 4 - 2, -1);
                PlaceRowOfBuildings(tiles, buildings, HalfX + 1, Config.TacticalSizeY / 4 + 1, 1);
                PlaceRowOfBuildings(tiles, buildings, HalfX + 1, Config.TacticalSizeY / 4 - 2, 1);

                for (int i = 0; i < Config.TacticalSizeX; i++)
                {
                    for (int j = 0; j < centerY; j++)
                    {
                        if (State.Rand.Next(3) == 0)
                            PlaceSwampDecoration(i, j);
                    }
                }

            }
            else
            {
                for (int i = 0; i < Config.TacticalSizeX; i++)
                {
                    for (int j = 0; j < centerY; j++)
                    {
                        tiles[i, j] = RandomSwamp(i, j);
                        PlaceSwampDecoration(i, j);
                    }

                }
            }

            for (int i = 0; i < Config.TacticalSizeX; i++)
            {
                for (int j = centerY; j < Config.TacticalSizeY; j++)
                {
                    tiles[i, j] = RandomSwamp(i, j);
                    PlaceSwampDecoration(i, j);
                }
            }
        }
        else
        {
            if (village != null)
            {
                for (int i = 0; i < Config.TacticalSizeX; i++)
                {
                    for (int j = 0; j < centerY; j++)
                    {
                        tiles[i, j] = RandomGrass(i, j);
                    }
                }
                PlaceRowOfBuildings(tiles, buildings, HalfX - 2, Config.TacticalSizeY / 4 + 1, -1);
                PlaceRowOfBuildings(tiles, buildings, HalfX - 2, Config.TacticalSizeY / 4 - 2, -1);
                PlaceRowOfBuildings(tiles, buildings, HalfX + 1, Config.TacticalSizeY / 4 + 1, 1);
                PlaceRowOfBuildings(tiles, buildings, HalfX + 1, Config.TacticalSizeY / 4 - 2, 1);

                for (int i = 0; i < Config.TacticalSizeX; i++)
                {
                    for (int j = 0; j < centerY; j++)
                    {
                        if (State.Rand.Next(3) == 0)
                            PlaceGrassDecoration(i, j);
                    }
                }

            }
            else
            {
                for (int i = 0; i < Config.TacticalSizeX; i++)
                {
                    for (int j = 0; j < centerY; j++)
                    {
                        tiles[i, j] = RandomGrass(i, j);
                        PlaceGrassDecoration(i, j);
                    }

                }
            }

            for (int i = 0; i < Config.TacticalSizeX; i++)
            {
                for (int j = centerY; j < Config.TacticalSizeY; j++)
                {
                    tiles[i, j] = RandomGrass(i, j);
                    PlaceGrassDecoration(i, j);
                }
            }
        }

        if (wall)
        {
            //generate wall and clear a good path through it
            int wallLeftOpening = (Config.TacticalSizeX / 2) - 2;
            int wallRightOpening = (Config.TacticalSizeX / 2) + 1;

            for (int i = 0; i < Config.TacticalSizeX; i++)
            {
                if (i < wallLeftOpening || i > wallRightOpening)
                {
                    tiles[i, centerY] = TacticalTileType.wall;
                    decTilesUsed[i, centerY] = 0;
                }
                else
                {
                    tiles[i, centerY] = defaultType;
                }
            }
            for (int i = wallLeftOpening - 1; i <= wallRightOpening + 1; i++)
            {
                tiles[i, centerY - 1] = defaultType;
                tiles[i, centerY + 1] = defaultType;
            }

        }

        if (village != null)
        {
            int baseTile;
            if (terrainType == TerrainType.Volcanic)
            {
                baseTile = 332;
            }
            else if (terrainType == TerrainType.Desert)
                baseTile = 316;
            else
                baseTile = 300;

            for (int y = 0; y < Config.TacticalSizeY; y++)
            {
                tiles[HalfX - 1, y] = (TacticalTileType)baseTile + 4;
                tiles[HalfX, y] = (TacticalTileType)baseTile + 5;
            }
            for (int x = 0; x < Config.TacticalSizeX; x++)
            {
                tiles[x, Config.TacticalSizeY / 4] = (TacticalTileType)baseTile + 1;
            }
            tiles[HalfX - 1, Config.TacticalSizeY / 4] = (TacticalTileType)baseTile + 6;
            tiles[HalfX, Config.TacticalSizeY / 4] = (TacticalTileType)baseTile + 7;

            TacticalTileType[,] tempTiles = new TacticalTileType[Config.TacticalSizeX, Config.TacticalSizeY / 2];
            for (int x = 0; x < Config.TacticalSizeX; x++)
            {
                for (int y = 0; y < Config.TacticalSizeY / 2; y++)
                {
                    tempTiles[x, y] = tiles[x, y];
                }
            }
            foreach (TacticalBuilding building in buildings)
            {
                for (int y = 0; y < building.Height; y++)
                {
                    for (int x = 0; x < building.Width; x++)
                    {
                        tiles[building.LowerLeftPosition.x + x, building.LowerLeftPosition.y + y] = defaultType;
                        tempTiles[building.LowerLeftPosition.x + x, building.LowerLeftPosition.y + y] = TacticalTileType.house1;
                    }
                }
            }

            for (int x = 1; x < Config.TacticalSizeX; x++)
            {
                for (int y = 1; y < Config.TacticalSizeY / 2; y++)
                {
                    if (State.Rand.Next(100) == 1)
                    {
                        if (tempTiles[x - 1, y - 1] == defaultType && tempTiles[x, y - 1] == defaultType && tempTiles[x - 1, y] == defaultType && tempTiles[x, y] == defaultType && decTilesUsed[x, y] == 0)
                        {
                            buildings.Add(RandomBuilding(x, y));
                            tempTiles[x, y] = TacticalTileType.house1;
                        }
                    }
                    else if ((terrainType == TerrainType.Grass || terrainType == TerrainType.Forest) && State.Rand.Next(12) == 0)
                    {

                        if (tempTiles[x - 1, y - 1] == defaultType && tempTiles[x, y - 1] == defaultType && tempTiles[x - 1, y] == defaultType && tempTiles[x, y] == defaultType)
                        {
                            tempTiles[x, y] = RandomGrass(x, y);
                        }
                    }
                }
            }

        }
        State.GameManager.TacticalMode.Buildings = buildings.ToArray();
        State.GameManager.TacticalMode.DecorationStorage = placedDecorations.ToArray();

        if (buildings != null)
        {
            foreach (var building in buildings)
            {
                for (int y = 0; y < building.Height; y++)
                {
                    for (int x = 0; x < building.Width; x++)
                    {
                        blockedTile[building.LowerLeftPosition.x + x, building.LowerLeftPosition.y + y] = true;
                    }
                }
            }
        }

        State.GameManager.TacticalMode.SetBlockedTiles(blockedTile);
        State.GameManager.TacticalMode.DecorationStorage = placedDecorations.ToArray();
        TacticalTileLogic tileLogic = new TacticalTileLogic();
        tiles = tileLogic.ApplyLogic(tiles);
        CalculateGoodTiles(ref tiles);

        if (wasWiped)
        {
            wasWiped = false;
            attempt++;
            tiles = GenMap(wall);
        }

        return tiles;

        TacticalTileType RandomGrass(int x, int y)
        {
            TacticalTileType ret;

            if (he_array[x, y] < Config.TacticalWaterValue - (0.01f * attempt))
            {
                ret = TacticalTileType.GrassOverWater;
                return ret;
            }

            ret = TacticalTileType.greengrass;

            return ret;
        }

        void PlaceGrassDecoration(int i, int j)
        {
            if (tiles[i, j] != TacticalTileType.GrassOverWater && terrainType == TerrainType.Forest && State.Rand.Next(7) == 0 && decTilesUsed[i, j] == 0)
            {
                TacticalDecoration decoration;
                TacDecType decType = TacticalDecorationList.GrassPureTrees[State.Rand.Next(TacticalDecorationList.GrassPureTrees.Length)];
                decoration = TacticalDecorationList.DecDict[decType];
                TryToPlaceDecoration(i, j, decoration, decType);
            }
            else if (tiles[i, j] != TacticalTileType.GrassOverWater && State.Rand.Next(8) == 0 && decTilesUsed[i, j] == 0)
            {
                TacticalDecoration decoration;
                TacDecType decType = TacticalDecorationList.GrassEnvironment[State.Rand.Next(TacticalDecorationList.GrassEnvironment.Length)];
                decoration = TacticalDecorationList.DecDict[decType];
                TryToPlaceDecoration(i, j, decoration, decType);

            }
        }

        TacticalTileType RandomBeach(int x, int y)
        {
            TacticalTileType ret;

            if (he_array[x, y] < Config.TacticalWaterValue - (0.01f * attempt))
            {
                ret = TacticalTileType.BeachOverOcean;
                return ret;
            }

            ret = (TacticalTileType)600;

            return ret;
        }

        void PlaceBeachDecoration(int i, int j)
        {
            if (tiles[i, j] != TacticalTileType.BeachOverOcean && State.Rand.Next(8) == 0 && decTilesUsed[i, j] == 0)
            {
                TacticalDecoration decoration;
                TacDecType decType = TacticalDecorationList.BeachEnvironment[State.Rand.Next(TacticalDecorationList.BeachEnvironment.Length)];
                decoration = TacticalDecorationList.DecDict[decType];
                TryToPlaceDecoration(i, j, decoration, decType);

            }
        }
        TacticalTileType RandomSwamp(int x, int y)
        {
            TacticalTileType ret;

            if (he_array[x, y] < Config.TacticalWaterValue - (0.01f * attempt))
            {
                ret = TacticalTileType.SwampOverBog;
                return ret;
            }

            ret = (TacticalTileType)700;

            return ret;
        }

        void PlaceSwampDecoration(int i, int j)
        {
            if (tiles[i, j] != TacticalTileType.SwampOverBog && State.Rand.Next(8) == 0 && decTilesUsed[i, j] == 0)
            {
                TacticalDecoration decoration;
                TacDecType decType = TacticalDecorationList.SwampEnvironment[State.Rand.Next(TacticalDecorationList.SwampEnvironment.Length)];
                decoration = TacticalDecorationList.DecDict[decType];
                TryToPlaceDecoration(i, j, decoration, decType);

            }
            if (tiles[i, j] == TacticalTileType.SwampOverBog && State.Rand.Next(8) == 0 && decTilesUsed[i, j] == 0)
            {
                TacticalDecoration decoration;
                TacDecType decType = TacticalDecorationList.SwampWaterEnvironment[State.Rand.Next(TacticalDecorationList.SwampWaterEnvironment.Length)];
                decoration = TacticalDecorationList.DecDict[decType];
                TryToPlaceDecoration(i, j, decoration, decType);

            }
        }

        TacticalBuilding RandomBuilding(int x, int y)
        {
            switch (State.Rand.Next(6))
            {
                case 0:
                case 1:
                    return new Well(new Vec2(x, y));
                case 2:
                case 3:
                    return new Barrels(new Vec2(x, y));
                case 4:
                    return new LogPile(new Vec2(x, y));
                default:
                    return new Log1x1(new Vec2(x, y));
            }


        }

        void TryToPlaceDecoration(int i, int j, TacticalDecoration decoration, TacDecType decorationType)
        {
            if (wall) //Can't obstruct the wall
            {
                if (j == centerY)
                    return;
                if (j < centerY && j + decoration.Tile.GetUpperBound(1) >= centerY)
                    return;
            }
            if (village != null) //Can't obstruct the path
            {
                if (i <= HalfX && i + decoration.Tile.GetLength(0) >= HalfX - 1)
                    return;
                if (j <= Config.TacticalSizeY / 4 && j + decoration.Tile.GetLength(1) >= Config.TacticalSizeY / 4)
                    return;
            }
            for (int x = 0; x < decoration.Tile.GetLength(0); x++)
            {
                for (int y = 0; y < decoration.Tile.GetLength(1); y++)
                {
                    if (x + i >= decTilesUsed.GetLength(0) || y + j >= decTilesUsed.GetLength(1))
                        continue;
                    if (decTilesUsed[x + i, y + j] != 0)
                        return;
                    if (blockedTile[x + i, y + j])
                        return;

                }
            }
            placedDecorations.Add(new DecorationStorage(new Vec2(i, j), decorationType));
            for (int x = 0; x < decoration.Tile.GetLength(0); x++)
            {
                for (int y = 0; y < decoration.Tile.GetLength(1); y++)
                {
                    if (x + i >= decTilesUsed.GetLength(0) || y + j >= decTilesUsed.GetLength(1))
                        continue;
                    decTilesUsed[x + i, y + j] = decoration.Tile[x, y];
                }
            }
            for (int x = 0; x < decoration.Width; x++)
            {
                for (int y = 0; y < decoration.Height; y++)
                {
                    if (x + i >= blockedTile.GetLength(0) || y + j >= blockedTile.GetLength(1))
                        continue;
                    blockedTile[x + i, y + j] = true;
                }
            }
        }

    }



    internal void PlaceRowOfBuildings(TacticalTileType[,] tiles, List<TacticalBuilding> buildings, int x, int y, int change)
    {
        int lastWidth = 0;
        for (int i = 0; i < 10; i++)
        {
            var building = RandomBuilding();
            if (building != null)
            {
                buildings.Add(building);
                lastWidth = building.Width;
            }
            else
            {
                lastWidth = 1;
            }
            if (building.Width == 2 && change < 0)
            {
                building.LowerLeftPosition.x--;
            }

            for (int xx = 0; xx < building.Width; xx++)
            {
                for (int yy = 0; yy < building.Height; yy++)
                {
                    blockedTile[building.LowerLeftPosition.x + xx, building.LowerLeftPosition.y + yy] = true;
                }
            }

            if (State.Rand.Next(3) == 0)
                lastWidth += 1;
            x += (lastWidth + 1) * change;
            if (x < 1 || x + 2 > tiles.GetUpperBound(0))
                break;
        }

        TacticalBuilding RandomBuilding()
        {
            Vec2 loc = new Vec2(x, y);
            switch (village.Race)
            {
                case Race.Kangaroos:
                    return GetRandomBuildingFrom(loc, typeof(LogCabin), typeof(Log1x2), typeof(Log1x1));


            }


            switch (State.Rand.Next(7))
            {
                case 0:
                case 1:
                    return new LogCabin(loc);
                case 2:
                    return new Log1x2(loc);
                case 3:
                    return new StoneHouse(loc);
                case 4:
                    return new CobbleStoneHouse(loc);
                case 5:
                    return new FancyStoneHouse(loc);
                default:
                    return new Log1x1(loc);
            }


        }
    }

    TacticalBuilding GetRandomBuildingFrom(Vec2 location, params Type[] buildings)
    {
        var rand = UnityEngine.Random.Range(0, buildings.Length);
        return (TacticalBuilding)Activator.CreateInstance(buildings[rand], location);
    }

    internal enum SpawnLocation
    {
        upper,
        upperMiddle,
        lowerMiddle,
        lower,
    }

    internal void CalculateGoodTiles(ref TacticalTileType[,] tiles)
    {
        Vec2 q = new Vec2(Config.TacticalSizeX / 2, Config.TacticalSizeY / 2);
        int h = Config.TacticalSizeY;
        int w = Config.TacticalSizeX;

        if (TacticalTileInfo.CanWalkInto(tiles[q.x, q.y], null) == false || blockedTile[q.x, q.y])
        {
            q = FindNearbyTile(tiles);
        }

        List<Vec2> visited = new List<Vec2>();

        Stack<Vec2> stack = new Stack<Vec2>();
        stack.Push(q);
        while (stack.Count > 0)
        {
            Vec2 p = stack.Pop();
            int x = p.x;
            int y = p.y;
            if (y < 0 || y > h - 1 || x < 0 || x > w - 1)
                continue;
            if (visited.Contains(p))
            {
                continue;
            }
            if (TacticalTileInfo.CanWalkInto(tiles[x, y], null) == false || blockedTile[x, y])
                continue;
            visited.Add(p);
            connectedGoodTiles[x, y] = true;
            stack.Push(new Vec2(x + 1, y));
            stack.Push(new Vec2(x + 1, y + 1));
            stack.Push(new Vec2(x + 1, y - 1));
            stack.Push(new Vec2(x - 1, y));
            stack.Push(new Vec2(x - 1, y + 1));
            stack.Push(new Vec2(x - 1, y - 1));
            stack.Push(new Vec2(x, y + 1));
            stack.Push(new Vec2(x, y - 1));
        }
        //It's very unsubtle, but it should almost never trigger, it's mainly designed as a failsafe
        if (visited.Count < .55f * Config.TacticalSizeX * Config.TacticalSizeY)
        {
            if (attempt >= maxAttempts)
            {
                Debug.Log("Tactical wipe Triggered (it failed too many times)");
                wasWiped = false;
            }
            else
            {
                wasWiped = true;
            }

            for (int x = 0; x < Config.TacticalSizeX; x++)
            {
                for (int y = 0; y < Config.TacticalSizeY; y++)
                {
                    tiles[x, y] = defaultType;
                    connectedGoodTiles[x, y] = true;
                    State.GameManager.TacticalMode.DecorationStorage = new DecorationStorage[0];
                    State.GameManager.TacticalMode.SetBlockedTiles(new bool[Config.TacticalSizeX, Config.TacticalSizeY]);
                }
            }
            TacticalTileLogic tileLogic = new TacticalTileLogic();
            tiles = tileLogic.ApplyLogic(tiles);
        }
        Vec2 FindNearbyTile(TacticalTileType[,] thisTiles)
        {
            for (int x = -3; x < 4; x++)
            {
                for (int y = -3; y < 4; y++)
                {
                    int px = q.x + x, py = q.y + y;
                    if (px >= 0 && py >= 0 && px < w && py < h &&
                        TacticalTileInfo.CanWalkInto(thisTiles[px, py], null) && !blockedTile[px, py])
                    {
                        return new Vec2(px, py);
                    }
                }
            }
            return q;
        }

    }

    internal Vec2i RandomActorPosition(TacticalTileType[,] tiles, bool[,] blockedTiles, List<Actor_Unit> units, SpawnLocation location, bool melee, int? spawnSide = null)
    {
        // Keep initial company formations within a short walk of their first unit,
        // even when lakes or other impassable terrain divide nearby tiles.
        if (spawnSide.HasValue && (location == SpawnLocation.upper || location == SpawnLocation.lower))
        {
            var anchor = units.FirstOrDefault(u => u != null && u.Unit.Side == spawnSide.Value);
            if (anchor != null)
            {
                int width = tiles.GetLength(0), height = tiles.GetLength(1);
                var distance = new int[width, height];
                for (int x = 0; x < width; x++) for (int y = 0; y < height; y++) distance[x, y] = -1;
                var queue = new Queue<Vec2i>();
                queue.Enqueue(anchor.Position); distance[anchor.Position.x, anchor.Position.y] = 0;
                var choices = new List<Vec2i>();
                while (queue.Count > 0)
                {
                    var at = queue.Dequeue();
                    bool onSide = location == SpawnLocation.upper ? at.y >= height / 2 : at.y < height / 2;
                    if (onSide && !units.Any(u => u.Position.Matches(at))) choices.Add(at);
                    if (distance[at.x, at.y] >= 6) continue;
                    for (int dx = -1; dx <= 1; dx++) for (int dy = -1; dy <= 1; dy++)
                    {
                        int x = at.x + dx, y = at.y + dy;
                        if ((dx == 0 && dy == 0) || x < 0 || y < 0 || x >= width || y >= height || distance[x, y] >= 0 ||
                            blockedTiles[x, y] || !connectedGoodTiles[x, y] || !TacticalTileInfo.CanWalkInto(tiles[x, y], null)) continue;
                        distance[x, y] = distance[at.x, at.y] + 1; queue.Enqueue(new Vec2i(x, y));
                    }
                }
                if (choices.Count > 0)
                {
                    int preferredY = location == SpawnLocation.upper ? height * (melee ? 5 : 6) / 8 : height * (melee ? 2 : 1) / 8;
                    var ordered = choices.OrderBy(p => distance[p.x, p.y] * 2 + Math.Abs(p.y - preferredY)).Take(6).ToArray();
                    return ordered[State.Rand.Next(ordered.Length)];
                }
            }
        }
        //check tile is valid
        Vec2i position = null;
        for (int attempt = 0; attempt < 1000; attempt++)
        {
            int x;
            if (attempt < 100)
            {
                int width = Math.Max(1, Config.TacticalSizeX / 3);
                x = (Config.TacticalSizeX - width) / 2 + State.Rand.Next(width);
            }
            else if (attempt < 200)
                x = Config.TacticalSizeX / 8 + State.Rand.Next(Config.TacticalSizeX * 3 / 4);
            else
                x = State.Rand.Next(Config.TacticalSizeX);

            switch (location)
            {
                case SpawnLocation.upper:
                    if (melee && attempt < 100)
                    {
                        position = new Vec2i(x, State.Rand.Next(Config.TacticalSizeY / 8) + Config.TacticalSizeY * 5 / 8);
                    }
                    else if (melee == false && attempt < 100)
                    {
                        position = new Vec2i(x, State.Rand.Next(Config.TacticalSizeY / 8) + Config.TacticalSizeY * 6 / 8);
                    }
                    else if (attempt < 400)
                        position = new Vec2i(x, State.Rand.Next(Config.TacticalSizeY / 4) + Config.TacticalSizeY * 5 / 8);
                    else
                        position = new Vec2i(x, State.Rand.Next(Config.TacticalSizeY / 2) + Config.TacticalSizeY / 2);
                    break;
                case SpawnLocation.lower:
                    if (melee && attempt < 100)
                    {
                        position = new Vec2i(x, State.Rand.Next(Config.TacticalSizeY / 8) + Config.TacticalSizeY * 2 / 8);
                    }
                    else if (melee == false && attempt < 100)
                    {
                        position = new Vec2i(x, State.Rand.Next(Config.TacticalSizeY / 8) + Config.TacticalSizeY / 8);
                    }
                    else if (attempt < 400)
                        position = new Vec2i(x, State.Rand.Next(Config.TacticalSizeY / 4) + Config.TacticalSizeY / 8);
                    else
                        position = new Vec2i(x, State.Rand.Next(Config.TacticalSizeY / 2));
                    break;
                case SpawnLocation.upperMiddle:
                    position = new Vec2i(x, State.Rand.Next(Math.Max(1, Config.TacticalSizeY / 8)) + Config.TacticalSizeY * 1 / 2);
                    break;
                case SpawnLocation.lowerMiddle:
                    position = new Vec2i(x, State.Rand.Next(Math.Max(1, Config.TacticalSizeY / 8)) + Config.TacticalSizeY * 3 / 8);
                    break;
                default:
                    position = new Vec2i(Config.TacticalSizeX / 8 + State.Rand.Next(Config.TacticalSizeX * 3 / 4), State.Rand.Next(Config.TacticalSizeY / 4) + Config.TacticalSizeY * 3 / 8);
                    break;
            }
            if (blockedTiles[position.x, position.y])
                continue;

            if (connectedGoodTiles[position.x, position.y] == false)
                continue;

            if (TacticalTileInfo.CanWalkInto(tiles[position.x, position.y], null))
            {
                bool success = true;
                for (int i = 0; i < units.Count; i++)
                {
                    if (units[i].Position.x == position.x && units[i].Position.y == position.y)
                    {
                        success = false;
                        break;
                    }
                }
                if (success)
                {
                    return position;
                }
            }

        }
        // Exhaustive fallback prevents spawning on a blocked or occupied tile.
        for (int y = 0; y < tiles.GetLength(1); y++)
            for (int x = 0; x < tiles.GetLength(0); x++)
                if (!blockedTiles[x, y] && connectedGoodTiles[x, y] && TacticalTileInfo.CanWalkInto(tiles[x, y], null) &&
                    !units.Exists(u => u.Position.x == x && u.Position.y == y))
                    return new Vec2i(x, y);
        throw new InvalidOperationException("The battlefield has no connected, unoccupied deployment tile.");

    }



    public float he_zoom = Config.TacticalTerrainFrequency;
    public float he_factor = 3; //1.8 to 4 look good
    public Vector2 he_seed = new Vector2(0, 0);


    float[,] he_array;


    //calculate the value of an element of the array based on noise and location
    float FractalNoise(int i, int j, float zoom, float factor, Vector2 seed)
    {
        i = i + Mathf.RoundToInt(seed.x * zoom);
        j = j + Mathf.RoundToInt(seed.y * zoom);
        //fractal behavior occurs here. Everything else is parameter fine-tuning
        return 0
        + Mathf.PerlinNoise(i / zoom, j / zoom) / 3
        + Mathf.PerlinNoise(i / (zoom / factor), j / (zoom / factor)) / 3
        + Mathf.PerlinNoise(i / (zoom / factor * factor), j / (zoom / factor * factor)) / 3;
    }


    void MakeArrays()
    {
        he_array = new float[Config.TacticalSizeX, Config.TacticalSizeY];
        RecalculateArray();
    }

    void RecalculateArray()
    {
        for (int i = 0; i < Config.TacticalSizeX; i++)
        {
            for (int j = 0; j < Config.TacticalSizeY; j++)
            {
                he_array[i, j] = FractalNoise(i, j, he_zoom, he_factor, he_seed);
            }
        }
    }


    //void DebugBlocked(TacticalTileType[,] tiles)
    //{
    //    StringBuilder sb = new StringBuilder();
    //    for (int y = Config.TacticalSizeY - 1; y >= 0; y--)
    //    {
    //        for (int x = 0; x < Config.TacticalSizeX; x++)
    //        {
    //            if (TacticalTileInfo.CanWalkInto(tiles[x, y], null) == false)
    //                sb.Append("=");
    //            else
    //                sb.Append(blockedTile[x, y] ? "+" : "0");
    //        }
    //        sb.AppendLine();
    //    }

    //    Debug.Log(sb.ToString());
    //}

    //void DebugGood()
    //{
    //    StringBuilder sb = new StringBuilder();
    //    for (int y = Config.TacticalSizeY - 1; y >= 0; y--)
    //    {
    //        for (int x = 0; x < Config.TacticalSizeX; x++)
    //        {
    //                sb.Append(connectedGoodTiles[x, y] ? "+" : "=");
    //        }
    //        sb.AppendLine();
    //    }

    //    Debug.Log(sb.ToString());
    //}


}
