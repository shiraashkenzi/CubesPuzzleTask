using System;
using System.Collections.Generic;
using System.Linq;
using HappyCubeBlueExample.Models;

namespace HappyCubeBlueExample.Logic
{

    //      [0]
    // [1]  [2]  [3]  [4]
    //      [5]
    //
    // Faces are indexed 0-5
    public class CubeSolver
    {
        private readonly List<Piece> pieces;
        private readonly int N;

       //0=top,1=right,2=bottom,3=left
        private readonly List<(int neigh, int myEdge, int neighEdge)>[] adjacency;

        public CubeSolver(List<Piece> pieces)
        {
            this.pieces = pieces;
            N = pieces[0].Size;

            adjacency = new List<(int, int, int)>[6];
            for (int i = 0; i < 6; i++) adjacency[i] = new List<(int, int, int)>();


            adjacency[0].Add((2, 2, 0));

            // 1 left: right -> 2.left
            adjacency[1].Add((2, 1, 3));

            // 2 front: top->0.bottom, bottom->5.top, left->1.right, right->3.left
            adjacency[2].Add((0, 0, 2));
            adjacency[2].Add((5, 2, 0));
            adjacency[2].Add((1, 3, 1));
            adjacency[2].Add((3, 1, 3));

            // 3 right: left->2.right, right->4.left
            adjacency[3].Add((2, 3, 1));
            adjacency[3].Add((4, 1, 3));

            // 4 back: left -> 3.right
            adjacency[4].Add((3, 3, 1));

            // 5 bottom: top -> 2.bottom
            adjacency[5].Add((2, 0, 2));
        }

        // Try to solve. Returns a placed array of oriented Pieces (length 6) or false.
        public bool Solve(out Piece[] solution)
        {
            solution = new Piece[6];
            var used = new bool[pieces.Count];

            // Use simple order with heuristic: place face 2 first (center) to reduce branching
            int[] placeOrder = new[] { 2, 0, 5, 1, 3, 4 };

            bool ok = PlaceFace(0, placeOrder, solution, used);
            return ok;
        }

        private bool PlaceFace(int step, int[] order, Piece[] sol, bool[] used)
        {
            if (step >= order.Length) return true;
            int faceIndex = order[step];
            for (int i = 0; i < pieces.Count; i++)
            {
                if (used[i]) continue;
                foreach (var orient in pieces[i].AllOrientations())
                {
                    if (Fits(faceIndex, orient, sol))
                    {
                        sol[faceIndex] = orient;
                        used[i] = true;
                        if (PlaceFace(step + 1, order, sol, used)) return true;
                        used[i] = false;
                        sol[faceIndex] = null;
                    }
                }
            }
            return false;
        }

        // Check compatibility with already placed neighbors
        private bool Fits(int faceIndex, Piece candidate, Piece[] sol)
        {
            foreach (var (neigh, myEdge, neighEdge) in adjacency[faceIndex])
            {
                var placed = sol[neigh];
                if (placed == null) continue; // neighbor not placed yet
                if (!EdgesMatch(candidate, myEdge, placed, neighEdge)) return false;
            }
            return true;
        }

        // Edge extraction (0=top,1=right,2=bottom,3=left)
        private char[] GetEdge(Piece p, int edge)
        {
            var arr = new char[N];
            if (edge == 0) for (int i = 0; i < N; i++) arr[i] = p.Grid[0, i];
            else if (edge == 2) for (int i = 0; i < N; i++) arr[i] = p.Grid[N - 1, i];
            else if (edge == 1) for (int i = 0; i < N; i++) arr[i] = p.Grid[i, N - 1];
            else if (edge == 3) for (int i = 0; i < N; i++) arr[i] = p.Grid[i, 0];
            return arr;
        }


        private bool EdgesMatch(Piece a, int edgeA, Piece b, int edgeB)
        {
            var eA = GetEdge(a, edgeA);
            var eB = GetEdge(b, edgeB);

            for (int i = 0; i < N; i++)
            {
                char ca = eA[i];
                char cb = eB[N - 1 - i]; // reversed orientation on neighbor edge
                // fail if both empty -> gap
                if (ca == ' ' && cb == ' ') return false;
                // otherwise OK (handles both complement and solid joins)
            }
            return true;
        }
    }
}
