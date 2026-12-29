using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using MonoGameLibrary.Graphics;

namespace MonoGameLibrary.Generator;

public abstract class Tile(Vector2 axialPosition, int elevation, int moisture, int temperature, bool blocked) : Sprite
{
    private Vector2 axialPosition = axialPosition;

    public Vector2 AxialPosition
    {
        get => axialPosition;
        protected set
        {
            axialPosition = value;
            oddRPosition = ToOddR(value);
        }
    }
    private Vector2 oddRPosition = ToOddR(axialPosition);
    public Vector2 OddRPosition
    {
        get => oddRPosition;
        protected set
        {
            oddRPosition = value;
            axialPosition = ToAxial(value);
        }
    }
    public bool Occupied { get; protected set; } = false;
    public bool Blocked { get; private set; } = blocked;
    public Dictionary<Directions, Tile> Neighbours { get; set; } = [];
    public int Elevation { get; set; } = elevation;
    public int Moisture { get; set; } = moisture;
    public int Temperature { get; set; } = temperature;
    public new Color Color = new(temperature, elevation, moisture);

    public static Vector2 ToAxial(int x, int y)
    {
        var parity = y & 1;
        var q = x - ((y - parity) / 2);
        var r = y;

        return new(q, r);
    }

    public static Vector2 ToAxial(Vector2 vector) => ToAxial((int)vector.X, (int)vector.Y);

    public static Vector2 ToOddR(int q, int r)
    {
        var parity = r & 1;
        var col = q + ((r - parity) / 2);
        var row = r;

        return new(col, row);
    }

    public static Vector2 ToOddR(Vector2 vector) => ToOddR((int)vector.X, (int)vector.Y);

    public static int HexAxialDistance(Vector2 v1, Vector2 v2) => (int)(Math.Abs(v1.X - v2.X)
        + Math.Abs(v1.X + v1.Y - v2.X - v2.Y)
        + Math.Abs(v1.Y - v2.Y)) / 2;

    public virtual void Update(GameTime gameTime)
    {

    }

    public virtual void Draw(GameTime gameTime)
    {

    }
}
