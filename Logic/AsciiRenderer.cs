using System;
using System.IO;
using HappyCubeBlueExample.Models;

namespace HappyCubeBlueExample.Logic
{
    public static class AsciiRenderer
    {

        //      [0]
        // [1]  [2]  [3]  [4]
        //      [5]
        public static void RenderAndSave(Piece[] faces, string outPath)
        {
            int N = faces[0].Size;
            int rows = N * 3;
            int cols = N * 4;
            char[,] canvas = new char[rows, cols];
            for (int r = 0; r < rows; r++) for (int c = 0; c < cols; c++) canvas[r, c] = ' ';

            void Place(Piece p, int topR, int leftC)
            {
                for (int r = 0; r < N; r++)
                    for (int c = 0; c < N; c++)
                        canvas[topR + r, leftC + c] = p.Grid[r, c];
            }

            Place(faces[0], 0, N);
            Place(faces[1], N, 0);
            Place(faces[2], N, N);
            Place(faces[3], N, 2 * N);
            Place(faces[4], N, 3 * N);
            Place(faces[5], 2 * N, N);

            Directory.CreateDirectory(Path.GetDirectoryName(outPath) ?? ".");
            using var sw = new StreamWriter(outPath);
            for (int r = 0; r < rows; r++)
            {
                var line = new char[cols];
                for (int c = 0; c < cols; c++) line[c] = canvas[r, c];
                // trim trailing spaces on each line for nicer file appearance
                sw.WriteLine(new string(line).TrimEnd());
            }
        }
    }
}
