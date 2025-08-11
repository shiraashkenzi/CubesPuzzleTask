using System;
using System.Collections.Generic;
using System.Text;

namespace HappyCubeBlueExample.Models
{
    // Represents a square piece (N x N), supports rotate/flip and enumerating distinct orientations.
    public class Piece
    {
        public string Name { get; }
        public char[,] Grid { get; }
        public int Size => Grid.GetLength(0);

        public Piece(string name, string[] rows)
        {
            Name = name;
            int n = rows.Length;
            Grid = new char[n, n];
            for (int r = 0; r < n; r++)
            {
                var line = rows[r].PadRight(n, ' ');
                for (int c = 0; c < n; c++) Grid[r, c] = line[c];
            }
        }

        // Create from grid
        private Piece(string name, char[,] grid)
        {
            Name = name;
            Grid = grid;
        }

        public Piece Rotate90()
        {
            int n = Size;
            char[,] g = new char[n, n];
            for (int r = 0; r < n; r++)
                for (int c = 0; c < n; c++)
                    g[c, n - 1 - r] = Grid[r, c];
            return new Piece(Name, g);
        }

        public Piece FlipHorizontal()
        {
            int n = Size;
            char[,] g = new char[n, n];
            for (int r = 0; r < n; r++)
                for (int c = 0; c < n; c++)
                    g[r, n - 1 - c] = Grid[r, c];
            return new Piece(Name, g);
        }

        // Enumerate all distinct orientations (rotations + flip)
        public IEnumerable<Piece> AllOrientations()
        {
            var seen = new HashSet<string>();
            Piece cur = this;
            for (int f = 0; f < 2; f++)
            {
                for (int rot = 0; rot < 4; rot++)
                {
                    var key = HashGrid(cur.Grid);
                    if (!seen.Contains(key))
                    {
                        seen.Add(key);
                        yield return cur;
                    }
                    cur = cur.Rotate90();
                }
                cur = cur.FlipHorizontal();
            }
        }

        private static string HashGrid(char[,] g)
        {
            var sb = new StringBuilder();
            int n = g.GetLength(0);
            for (int r = 0; r < n; r++)
                for (int c = 0; c < n; c++)
                    sb.Append(g[r, c]);
            return sb.ToString();
        }
    }
}
