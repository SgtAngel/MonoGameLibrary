
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace MonoGameLibrary.Generator;

public class NoiseGenerator(int width, int height, int gridSize, int octaves = 4, double persistence = 0.5d)
{
    public int Width { get; private set; } = width;
    public int Height { get; private set; } = height;
    public int GridSize { get; private set; } = gridSize;
    public int Octaves { get; private set; } = octaves;
    public double Persistence { get; private set; } = persistence;

    public class PerlinNoise
    {
        private readonly int[] permutation;

        public PerlinNoise(int seed)
        {
            Random rand = new(seed);

            // Create permutation table
            permutation = new int[512];
            for (int i = 0; i < 256; i++)
            {
                permutation[i] = i;
            }

            // Shuffle the array
            for (int i = 255; i > 0; i--)
            {
                int j = rand.Next(i + 1);
                (permutation[i], permutation[j]) = (permutation[j], permutation[i]);
            }

            // Duplicate the permutation table to avoid overflow
            for (int i = 0; i < 256; i++)
            {
                permutation[256 + i] = permutation[i];
            }
        }

        private static double Fade(double t)
        {
            // 6t^5 - 15t^4 + 10t^3 (Improved smoothing function by Ken Perlin)
            return t * t * t * (t * (t * 6 - 15) + 10);
        }

        private static double Lerp(double t, double a, double b)
        {
            return a + t * (b - a);
        }

        private static double Grad(int hash, double x, double y)
        {
            // Convert low 4 bits of hash code into 12 gradient directions
            int h = hash & 15;
            double u = h < 8 ? x : y;
            double v = h < 4 ? y : (h == 12 || h == 14 ? x : 0);
            return ((h & 1) == 0 ? u : -u) + ((h & 2) == 0 ? v : -v);
        }

        public double Noise(double x, double y)
        {
            // Find unit cube that contains point
            int X = (int)Math.Floor(x) & 255;
            int Y = (int)Math.Floor(y) & 255;

            // Find relative x, y of point in cube
            x -= Math.Floor(x);
            y -= Math.Floor(y);

            // Compute fade curves for each of x, y
            double u = Fade(x);
            double v = Fade(y);

            // Hash coordinates of the 4 cube corners
            int A = permutation[X] + Y;
            int AA = permutation[A];
            int AB = permutation[A + 1];
            int B = permutation[X + 1] + Y;
            int BA = permutation[B];
            int BB = permutation[B + 1];

            // Add blended results from 4 corners of cube
            double res = Lerp(v,
                Lerp(u,
                    Grad(permutation[AA], x, y),
                    Grad(permutation[BA], x - 1, y)
                ),
                Lerp(u,
                    Grad(permutation[AB], x, y - 1),
                    Grad(permutation[BB], x - 1, y - 1)
                )
            );

            return res;
        }

        public double OctaveNoise(double x, double y, int octaves, double persistence = 0.5)
        {
            double total = 0;
            double frequency = 1;
            double amplitude = 1;
            double maxValue = 0;

            for (int i = 0; i < octaves; i++)
            {
                total += Noise(x * frequency, y * frequency) * amplitude;
                maxValue += amplitude;
                amplitude *= persistence;
                frequency *= 2;
            }

            return total / maxValue;
        }

        public void GenerateNoiseImage(string outputPath, int width, int height, double scale = 10.0, int octaves = 4, double persistence = 0.5)
        {
#pragma warning disable CA1416 // Validate platform compatibility
            using Bitmap bitmap = new(width, height);
#pragma warning restore CA1416 // Validate platform compatibility
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    // Sample the noise at scaled coordinates
                    double nx = x / scale;
                    double ny = y / scale;

                    // Get noise value
                    double value = OctaveNoise(nx, ny, octaves, persistence);

                    // Normalize the value from [-1, 1] to [0, 1]
                    value = (value + 1) * 0.5;

                    // Convert to grayscale color (0-255)
                    int grayscale = (int)(value * 255);
                    grayscale = Math.Max(0, Math.Min(255, grayscale)); // Clamp values

                    Color pixelColor = Color.FromArgb(grayscale, grayscale, grayscale);
#pragma warning disable CA1416 // Validate platform compatibility
                    bitmap.SetPixel(x, y, pixelColor);
#pragma warning restore CA1416 // Validate platform compatibility
                }
            }

            string fileExtension = ".png";
            if (!outputPath.EndsWith(fileExtension))
                outputPath += fileExtension;

            // Save the bitmap
#pragma warning disable CA1416 // Validate platform compatibility
            bitmap.Save(outputPath, ImageFormat.Png);
#pragma warning restore CA1416 // Validate platform compatibility

            Console.WriteLine($"Image has been generated in: {outputPath}");
        }
    }

    public void GenerateHeightMap(int seed = 0, string fileName = "default.png")
    {
        if (seed == 0)
        {
            Random random = new();
            seed = (int)(random.NextInt64() / 2);
        }
        // Create a new Perlin noise generator with a seed


    }
}