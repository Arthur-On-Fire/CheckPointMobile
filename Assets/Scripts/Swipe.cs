using UnityEngine;

public class Swipe : MonoBehaviour
{
    private Vector2 startTouch;
    private Vector2 endTouch;

    public float minSwipe = 50f;

    public Player player;

   
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
            startTouch = Input.mousePosition;

        if (Input.GetMouseButtonUp(0))
        {
            endTouch = Input.mousePosition;
            DetectSwipe();
        }
    }

    void DetectSwipe()
    {
        Vector2 delta = endTouch - startTouch;

        if (delta.magnitude < minSwipe)
            return;

        if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
        {
            if (delta.x > 0)
                player.Move(Vector2.right);
            else
                player.Move(Vector2.left);
        }
        else
        {
            if (delta.y > 0)
                player.Move(Vector2.up);
            else
                player.Move(Vector2.down);
        }
    }
}
