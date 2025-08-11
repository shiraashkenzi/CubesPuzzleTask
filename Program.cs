using System;
using System.Collections.Generic;
using System.IO;
using HappyCubeBlueExample.Models;
using HappyCubeBlueExample.Logic;

namespace HappyCubeBlueExample
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("HappyCube Blue Solver (Standard Template)");

            var pieces = LoadStandardPieces_Shuffled(); // shuffled order so solver must find mapping
            var solver = new CubeSolver(pieces);
            if (solver.Solve(out var solution))
            {
                Console.WriteLine("Solution found!");
                // print mapping
                for (int i = 0; i < solution.Length; i++)
                {
                    Console.WriteLine($"Face {i}: piece \"{solution[i].Name}\"");
                }

                AsciiRenderer.RenderAndSave(solution, Path.Combine("out", "solution.txt"));
                Console.WriteLine("Saved to out/solution.txt");
            }
            else
            {
                Console.WriteLine("No solution found.");
            }
        }

        static List<Piece> LoadStandardPieces_Shuffled()
        {
            
            var faceDefs = new List<(string name, string[] rows)>()
            {
                ("F0", new[]
                {
                    " ooo ",
                    "o   o",
                    "o   o",
                    "o   o",
                    " ooo "
                }),
                ("F1", new[]
                {
                    "o o o",
                    "ooooo",
                    "o   o",
                    "ooooo",
                    "o o o"
                }),
                ("F2", new[]
                {
                    "o   o",
                    "ooooo",
                    "o o o",
                    "ooooo",
                    "o   o"
                }),
                ("F3", new[]
                {
                    " o o ",
                    "ooooo",
                    "o   o",
                    "ooooo",
                    " o o "
                }),
                ("F4", new[]
                {
                    " ooo ",
                    "ooooo",
                    "o   o",
                    "ooooo",
                    " ooo "
                }),
                ("F5", new[]
                {
                    " o o ",
                    "o o o",
                    "ooooo",
                    "o o o",
                    " o o "
                })
            };

            // create pieces
            var list = new List<Piece>();
            foreach (var (name, rows) in faceDefs)
            {
                list.Add(new Piece(name, rows));
            }

            // shuffle order so solver must find positions
            var rnd = new Random(12345);
            for (int i = 0; i < list.Count * 3; i++)
            {
                int a = rnd.Next(list.Count), b = rnd.Next(list.Count);
                var tmp = list[a]; list[a] = list[b]; list[b] = tmp;
            }

            return list;
        }
    }
}
