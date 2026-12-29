using System;
using System.Collections.Generic;
using System.Drawing;
using Microsoft.Xna.Framework;
namespace MonoGameLibrary.Generator;

public abstract class GeneratorBase<T, K> where T : Enum where K : Tile
{
    protected static Random Random { get; private set; } = new Random();
    protected static int RandomInt(int min, int max) => Random.Next(min, max);
    protected static Bitmap HeightMap { get; private set; }
    protected static Bitmap MoistureMap { get; private set; }
    protected static Bitmap TemperatureMap { get; private set; }

    public static void Initialize(string heightPath, string moisturePath, string temperaturePath)
    {
#pragma warning disable CA1416 // Validate platform compatibility
        HeightMap ??= (Bitmap)Image.FromFile(heightPath);
        MoistureMap ??= (Bitmap)Image.FromFile(moisturePath);
        TemperatureMap ??= (Bitmap)Image.FromFile(temperaturePath);
#pragma warning restore CA1416 // Validate platform compatibility
    }

    public static readonly SortedDictionary<Directions, Vector2> DirectionsSquareFlatTop = new()
    {
        {Directions.North, new(0,-1)},
        {Directions.NorthEast, new(1,-1)},
        {Directions.East, new(1,0)},
        {Directions.SouthEast, new(1,1)},
        {Directions.South, new(0,1)},
        {Directions.SouthWest, new(-1,1)},
        {Directions.West, new(-1,0)},
        {Directions.NorthWest, new(-1,-1)}
    };

    public static readonly SortedDictionary<Directions, Vector2> DirectionsHexPointTop = new()
    {
        {Directions.NorthEast, new(1,-1)},
        {Directions.East, new(1,0)},
        {Directions.SouthEast, new(0,1)},
        {Directions.SouthWest, new(-1,1)},
        {Directions.West, new(-1,0)},
        {Directions.NorthWest, new(0,-1)}
    };

    public static readonly SortedDictionary<Directions, Vector2> DirectionsHexFlatTop = new()
    {
        {Directions.North, new(0,-1)},
        {Directions.NorthEast, new(1,-1)},
        {Directions.SouthEast, new(1,0)},
        {Directions.South, new(0,1)},
        {Directions.SouthWest, new(-1,1)},
        {Directions.NorthWest, new(-1,0)},
    };

    public abstract List<K> Generate(T type, int size, Vector2 position);

    protected enum ClimateType
    {
        Sea,
        Badlands,
        Grasslands,
        Mountains,
        Glacier
    }
}
