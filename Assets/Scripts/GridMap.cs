using System.Collections.Generic;
using UnityEngine;

namespace CatchTheTreasure
{
    /// <summary>
    /// Grille du niveau : collisions avec les murs, ligne de vue et
    /// champ de distance (BFS) pour que les gardes trouvent le chemin vers le joueur.
    /// Une case = 1 unité Unity. La ligne 0 du texte est en haut de l'écran.
    /// </summary>
    public class GridMap
    {
        static readonly Vector2Int[] Dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        readonly char[,] tiles;
        readonly int[,] dist;
        readonly Queue<Vector2Int> queue = new Queue<Vector2Int>();
        Vector2Int distGoal = new Vector2Int(int.MinValue, int.MinValue);

        public int Width { get; }
        public int Height { get; }
        public bool DoorsOpen { get; set; }

        public GridMap(string[] rows)
        {
            Height = rows.Length;
            Width = rows[0].Length;
            tiles = new char[Width, Height];
            dist = new int[Width, Height];
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                    tiles[x, y] = x < rows[y].Length ? rows[y][x] : '#';
        }

        public char this[int x, int y] => InBounds(x, y) ? tiles[x, y] : '#';
        public char this[Vector2Int t] => this[t.x, t.y];

        public bool InBounds(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;

        public bool IsWall(int x, int y)
        {
            char c = this[x, y];
            return c == '#' || (c == 'D' && !DoorsOpen);
        }

        public bool IsWall(Vector2Int t) => IsWall(t.x, t.y);

        public Vector2 TileToWorld(int x, int y) => new Vector2(x - Width * 0.5f + 0.5f, Height * 0.5f - y - 0.5f);
        public Vector2 TileToWorld(Vector2Int t) => TileToWorld(t.x, t.y);

        public Vector2Int WorldToTile(Vector2 p) =>
            new Vector2Int(Mathf.FloorToInt(p.x + Width * 0.5f), Mathf.FloorToInt(Height * 0.5f - p.y));

        /// <summary>Le carré de demi-côté r centré en p touche-t-il un mur ?</summary>
        public bool Overlaps(Vector2 p, float r)
        {
            const float eps = 0.0001f;
            int x0 = Mathf.FloorToInt(p.x - r + Width * 0.5f);
            int x1 = Mathf.FloorToInt(p.x + r + Width * 0.5f - eps);
            int y0 = Mathf.FloorToInt(Height * 0.5f - (p.y + r));
            int y1 = Mathf.FloorToInt(Height * 0.5f - (p.y - r) - eps);
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                    if (IsWall(x, y)) return true;
            return false;
        }

        /// <summary>
        /// Déplacement avec glissement le long des murs (axe X puis axe Y).
        /// cornerAssist recentre doucement dans les couloirs pour ne pas accrocher les angles.
        /// </summary>
        public Vector2 Move(Vector2 p, Vector2 d, float r, bool cornerAssist)
        {
            if (d.x != 0f)
            {
                var t = new Vector2(p.x + d.x, p.y);
                if (!Overlaps(t, r)) p = t;
                else if (cornerAssist && Mathf.Abs(d.x) >= Mathf.Abs(d.y)) p = Nudge(p, Mathf.Abs(d.x), r, false);
            }
            if (d.y != 0f)
            {
                var t = new Vector2(p.x, p.y + d.y);
                if (!Overlaps(t, r)) p = t;
                else if (cornerAssist && Mathf.Abs(d.y) > Mathf.Abs(d.x)) p = Nudge(p, Mathf.Abs(d.y), r, true);
            }
            return p;
        }

        Vector2 Nudge(Vector2 p, float amount, float r, bool alongX)
        {
            Vector2 center = TileToWorld(WorldToTile(p));
            Vector2 t = p;
            if (alongX) t.x = Mathf.MoveTowards(p.x, center.x, amount);
            else t.y = Mathf.MoveTowards(p.y, center.y, amount);
            return Overlaps(t, r) ? p : t;
        }

        public bool LineOfSight(Vector2 a, Vector2 b)
        {
            int steps = Mathf.CeilToInt(Vector2.Distance(a, b) / 0.2f);
            for (int i = 1; i < steps; i++)
                if (IsWall(WorldToTile(Vector2.Lerp(a, b, i / (float)steps)))) return false;
            return true;
        }

        /// <summary>Recalcule la distance (en cases) de chaque case jusqu'au joueur.</summary>
        public void UpdateDistanceField(Vector2Int goal, bool force = false)
        {
            if (!force && goal == distGoal) return;
            distGoal = goal;
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                    dist[x, y] = int.MaxValue;
            if (!InBounds(goal.x, goal.y) || IsWall(goal)) return;

            queue.Clear();
            dist[goal.x, goal.y] = 0;
            queue.Enqueue(goal);
            while (queue.Count > 0)
            {
                var c = queue.Dequeue();
                foreach (var d in Dirs)
                {
                    var n = c + d;
                    if (!InBounds(n.x, n.y) || IsWall(n) || dist[n.x, n.y] != int.MaxValue) continue;
                    dist[n.x, n.y] = dist[c.x, c.y] + 1;
                    queue.Enqueue(n);
                }
            }
        }

        /// <summary>Case voisine qui rapproche le plus du joueur (ou la case actuelle si aucun chemin).</summary>
        public Vector2Int NextStep(Vector2Int from)
        {
            if (!InBounds(from.x, from.y)) return from;
            int best = dist[from.x, from.y];
            var result = from;
            foreach (var d in Dirs)
            {
                var n = from + d;
                if (!InBounds(n.x, n.y)) continue;
                if (dist[n.x, n.y] < best)
                {
                    best = dist[n.x, n.y];
                    result = n;
                }
            }
            return result;
        }
    }
}
