using UnityEngine;

/// <summary>
/// One wall block: 1 x 2 x 1 units. Blocks characters, line of sight and bullets.
/// For a longer wall, place more blocks. Do not stretch it.
/// </summary>
[RequireComponent(typeof(BoxCollider))]
public class Wall : Obstacle { }
