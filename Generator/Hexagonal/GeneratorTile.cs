using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace MonoGameLibrary.Generator.Hexagonal;

public class GeneratorTile<T>(Vector2 axialPosition, int elevation, int moisture, int temperature, bool blocked = false) : Tile(axialPosition, elevation, moisture, temperature, blocked) where T : Enum
{
    public List<T> PossibleNeighbours { get; protected set; }
}
