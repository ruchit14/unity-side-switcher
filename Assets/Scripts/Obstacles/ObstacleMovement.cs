using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{
    public ObstacleSO so;
    int movementY = -1;

    private void Update()
    {
        move();
    }

    private void LateUpdate()
    {
        if(transform.position.y <= -10)
        {
            Destroy(gameObject);
        }
    }

    void move()
    {
        transform.position += new Vector3(0, movementY, 0) * Time.deltaTime * so.Speed;
    }
}
