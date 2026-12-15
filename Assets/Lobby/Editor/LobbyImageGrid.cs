using System.Collections.Generic;
using UnityEngine;

public class LobbyImageGrid
{
    public class Block
    {
        public int X;
        public int Y;
        public int Width;
        public int Height;
        public Color Color;
        public bool IsBackground;
    }

    private const int Empty = -1;

    public readonly int Width;
    public readonly int Height;
    public readonly List<Block> Blocks = new List<Block>();

    private readonly int[,] _cells;

    public LobbyImageGrid(Color[] pixels, int imageWidth, int imageHeight, int detail, int colorCount)
    {
        Width = Mathf.Min(detail, imageWidth);
        Height = Mathf.Max(1, Mathf.RoundToInt((float)imageHeight * Width / imageWidth));
        _cells = new int[Width, Height];

        Color[,] averages = Shrink(pixels, imageWidth, imageHeight);
        List<Color> palette = FindPalette(averages, colorCount);
        AssignColors(averages, palette);
        AddBackground(palette);
        AddBlocks(palette);
    }

    private Color[,] Shrink(Color[] pixels, int imageWidth, int imageHeight)
    {
        Color[,] averages = new Color[Width, Height];
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                int startX = x * imageWidth / Width;
                int startY = y * imageHeight / Height;
                int endX = Mathf.Max(startX + 1, (x + 1) * imageWidth / Width);
                int endY = Mathf.Max(startY + 1, (y + 1) * imageHeight / Height);

                Color sum = new Color(0f, 0f, 0f, 0f);
                float alpha = 0f;
                for (int py = startY; py < endY; py++)
                {
                    for (int px = startX; px < endX; px++)
                    {
                        Color pixel = pixels[py * imageWidth + px];
                        sum += pixel * pixel.a;
                        alpha += pixel.a;
                    }
                }

                int count = (endX - startX) * (endY - startY);
                if (alpha / count < 0.5f)
                {
                    _cells[x, y] = Empty;
                }
                else
                {
                    averages[x, y] = new Color(sum.r / alpha, sum.g / alpha, sum.b / alpha, 1f);
                }
            }
        }

        return averages;
    }

    private List<Color> FindPalette(Color[,] averages, int colorCount)
    {
        List<Color> palette = new List<Color>();
        while (palette.Count < colorCount)
        {
            float farthest = 0.001f;
            Color next = Color.black;
            bool found = false;
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (_cells[x, y] == Empty) continue;

                    float distance = float.MaxValue;
                    if (palette.Count > 0)
                    {
                        distance = Distance(averages[x, y], palette[Nearest(averages[x, y], palette)]);
                    }

                    if (distance > farthest)
                    {
                        farthest = distance;
                        next = averages[x, y];
                        found = true;
                    }
                }
            }

            if (!found) break;
            palette.Add(next);
        }

        for (int pass = 0; pass < 10; pass++)
        {
            Color[] sums = new Color[palette.Count];
            int[] counts = new int[palette.Count];
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (_cells[x, y] == Empty) continue;

                    int index = Nearest(averages[x, y], palette);
                    sums[index] += averages[x, y];
                    counts[index]++;
                }
            }

            for (int i = 0; i < palette.Count; i++)
            {
                if (counts[i] > 0)
                {
                    palette[i] = sums[i] / counts[i];
                }
            }
        }

        return palette;
    }

    private void AssignColors(Color[,] averages, List<Color> palette)
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (_cells[x, y] != Empty)
                {
                    _cells[x, y] = Nearest(averages[x, y], palette);
                }
            }
        }
    }

    private void AddBackground(List<Color> palette)
    {
        int[] counts = new int[palette.Count];
        foreach (int cell in _cells)
        {
            if (cell == Empty) return;
            counts[cell]++;
        }

        int background = 0;
        for (int i = 1; i < counts.Length; i++)
        {
            if (counts[i] > counts[background])
            {
                background = i;
            }
        }

        Blocks.Add(new Block { Width = Width, Height = Height, Color = palette[background], IsBackground = true });

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (_cells[x, y] == background)
                {
                    _cells[x, y] = Empty;
                }
            }
        }
    }

    private void AddBlocks(List<Color> palette)
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                int color = _cells[x, y];
                if (color == Empty) continue;

                int blockWidth = 1;
                while (x + blockWidth < Width && _cells[x + blockWidth, y] == color)
                {
                    blockWidth++;
                }

                int blockHeight = 1;
                while (y + blockHeight < Height && IsRowFilled(x, y + blockHeight, blockWidth, color))
                {
                    blockHeight++;
                }

                for (int by = y; by < y + blockHeight; by++)
                {
                    for (int bx = x; bx < x + blockWidth; bx++)
                    {
                        _cells[bx, by] = Empty;
                    }
                }

                Blocks.Add(new Block { X = x, Y = y, Width = blockWidth, Height = blockHeight, Color = palette[color] });
            }
        }
    }

    private bool IsRowFilled(int startX, int y, int width, int color)
    {
        for (int x = startX; x < startX + width; x++)
        {
            if (_cells[x, y] != color) return false;
        }

        return true;
    }

    private static int Nearest(Color color, List<Color> palette)
    {
        int nearest = 0;
        for (int i = 1; i < palette.Count; i++)
        {
            if (Distance(color, palette[i]) < Distance(color, palette[nearest]))
            {
                nearest = i;
            }
        }

        return nearest;
    }

    private static float Distance(Color a, Color b)
    {
        float r = a.r - b.r;
        float g = a.g - b.g;
        float bl = a.b - b.b;
        return r * r + g * g + bl * bl;
    }
}
