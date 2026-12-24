using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Finds the way around walls. The arena is split into 1-unit cells and every cell knows its
/// distance to the goal, so a character just walks towards smaller numbers.
/// With nothing in the way, characters simply walk straight at the goal.
/// </summary>
public class PathField
{
    // Long enough that a chaser commits to one side of a wall instead of turning back and forth.
    private const float RefreshSeconds = 0.6f;

    private class Field
    {
        public bool[,] blocked;
        public float[,] distance;
        public Vector2Int goal = new Vector2Int(-1, -1);
        public float nextRefresh;
    }

    private readonly int width;
    private readonly int depth;
    private readonly Dictionary<float, Field> fields = new Dictionary<float, Field>(); // one per body size

    public PathField(Vector2 arenaSize)
    {
        width = Mathf.RoundToInt(arenaSize.x);
        depth = Mathf.RoundToInt(arenaSize.y);
    }

    /// <summary>Direction to walk from one point to reach another, for a body of this radius.</summary>
    public Vector3 Direction(Vector3 from, Vector3 to, float radius)
    {
        Vector3 straight = Flat(to - from);
        if (CanWalkStraight(from, straight, radius)) return straight.normalized;

        Field field = GetField(to, radius);
        Vector2Int cell = CellOf(from);
        Vector3 best = straight;

        // Follow the path a few cells ahead, as far as the walk there is clear.
        for (int step = 0; step < 6; step++)
        {
            Vector2Int next = LowestNeighbour(field, cell);
            if (next == cell) break;
            Vector3 toCell = Flat(CenterOf(next) - from);
            if (step > 0 && !CanWalkStraight(from, toCell, radius)) break;
            best = toCell;
            cell = next;
        }
        return best.normalized;
    }

    // Three lines: the middle of the body and both of its sides, so corners never catch it.
    private static bool CanWalkStraight(Vector3 from, Vector3 offset, float radius)
    {
        Vector3 start = from + Vector3.up * StandardBody.Height * 0.5f;
        Vector3 side = Vector3.Cross(Vector3.up, offset.normalized) * (radius + 0.05f);
        return !Physics.Raycast(start, offset, offset.magnitude, Layers.WallMask)
            && !Physics.Raycast(start + side, offset, offset.magnitude, Layers.WallMask)
            && !Physics.Raycast(start - side, offset, offset.magnitude, Layers.WallMask);
    }

    private Field GetField(Vector3 goal, float radius)
    {
        if (!fields.TryGetValue(radius, out Field field))
            fields[radius] = field = new Field { blocked = FindBlockedCells(radius), distance = new float[width, depth] };

        Vector2Int goalCell = CellOf(goal);
        if (goalCell != field.goal && Time.time >= field.nextRefresh)
        {
            field.goal = goalCell;
            field.nextRefresh = Time.time + RefreshSeconds;
            Fill(field);
        }
        return field;
    }

    private bool[,] FindBlockedCells(float radius)
    {
        bool[,] blocked = new bool[width, depth];
        for (int x = 0; x < width; x++)
            for (int z = 0; z < depth; z++)
                blocked[x, z] = Physics.CheckSphere(CenterOf(new Vector2Int(x, z)) + Vector3.up, radius * 0.9f, Layers.WallMask);
        return blocked;
    }

    private void Fill(Field field)
    {
        for (int x = 0; x < width; x++)
            for (int z = 0; z < depth; z++)
                field.distance[x, z] = float.MaxValue;

        Queue<Vector2Int> open = new Queue<Vector2Int>();
        field.distance[field.goal.x, field.goal.y] = 0f;
        open.Enqueue(field.goal);

        while (open.Count > 0)
        {
            Vector2Int cell = open.Dequeue();
            foreach (Vector2Int next in Neighbours(field, cell))
            {
                float distance = field.distance[cell.x, cell.y] + (next - cell).magnitude;
                if (distance >= field.distance[next.x, next.y] - 0.001f) continue;
                field.distance[next.x, next.y] = distance;
                open.Enqueue(next);
            }
        }
    }

    private Vector2Int LowestNeighbour(Field field, Vector2Int cell)
    {
        Vector2Int best = cell;
        foreach (Vector2Int next in Neighbours(field, cell))
            if (field.distance[next.x, next.y] < field.distance[best.x, best.y])
                best = next;
        return best;
    }

    // The 8 cells around, without cutting across wall corners.
    private IEnumerable<Vector2Int> Neighbours(Field field, Vector2Int cell)
    {
        for (int x = -1; x <= 1; x++)
            for (int z = -1; z <= 1; z++)
            {
                if (x == 0 && z == 0) continue;
                Vector2Int next = new Vector2Int(cell.x + x, cell.y + z);
                if (!IsFree(field, next)) continue;
                if (x != 0 && z != 0 &&
                    (!IsFree(field, new Vector2Int(next.x, cell.y)) || !IsFree(field, new Vector2Int(cell.x, next.y)))) continue;
                yield return next;
            }
    }

    private bool IsFree(Field field, Vector2Int cell) =>
        cell.x >= 0 && cell.y >= 0 && cell.x < width && cell.y < depth && !field.blocked[cell.x, cell.y];

    private Vector2Int CellOf(Vector3 p) => new Vector2Int(
        Mathf.Clamp(Mathf.FloorToInt(p.x + width * 0.5f), 0, width - 1),
        Mathf.Clamp(Mathf.FloorToInt(p.z + depth * 0.5f), 0, depth - 1));

    private Vector3 CenterOf(Vector2Int cell) =>
        new Vector3(cell.x + 0.5f - width * 0.5f, 0f, cell.y + 0.5f - depth * 0.5f);

    private static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
}
