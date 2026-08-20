using UnityEngine;

public class Obstacle : MonoBehaviour
{
    private void Update()
    {
        float speed = GameSpeedManager.Instance.CurrentSpeed;
        transform.position += speed * Time.deltaTime * Vector3.left;

        if (transform.position.x < -15f)
            ObstaclePool.Instance.ReleaseObstacle(this);
    }
}