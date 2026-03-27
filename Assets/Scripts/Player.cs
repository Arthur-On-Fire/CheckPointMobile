using UnityEngine;

public class Player : MonoBehaviour
{
    public float speed = 8f;

    private Vector2 direction;
    private bool isMoving = false;


    void Update()
    {
        if (isMoving)
        {
            transform.Translate(direction * speed * Time.deltaTime);
        }
    }

    public void Move(Vector2 dir)
    {
        if (!isMoving)
        {
            direction = dir;
            isMoving = true;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            isMoving = false;
        }
    }
}
