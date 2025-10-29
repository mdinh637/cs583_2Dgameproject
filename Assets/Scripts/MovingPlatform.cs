using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    private int i; //index for current target point

    public float speed = 2f; //speed of platform movement
    public Transform[] points; //array of points platform will move between

    void Start()
    {
        transform.position = points[0].position; //start at first point
    }

    void Update()
    {
        //check if platform has reached target point
        if (Vector2.Distance(transform.position, points[i].position) < 0.01f)
        {
            i++;
            if (i == points.Length)
            {
                i = 0; //loop back to first point
            }
        }

        //move platform towards current target point
        transform.position = Vector2.MoveTowards(transform.position, points[i].position, speed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //made player child of platform so that the player would move with it too
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        //revoke platform rights as a parent for player when no longer on it
        if (collision.gameObject.CompareTag("Player"))
        {
            if (gameObject.activeInHierarchy && collision.transform.parent == transform)
            {
                collision.transform.SetParent(null);
            }
        }
    }
}
