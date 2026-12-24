using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Wall : Obstacle
{
    private void Awake()
    {
        gameObject.tag = "Wall"; 
    }

   
    public void BlockMovement()
    {
    }

    public void BlockBullets()
    {
    }
}
