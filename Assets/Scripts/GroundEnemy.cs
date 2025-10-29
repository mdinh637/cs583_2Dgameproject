using UnityEngine;
using System.Collections;

public class GroundEnemy : MonoBehaviour
{
    private int i; //index for current point that enemies move to
    private SpriteRenderer sr; //reference to sprite renderer

    public float speed = 2f; //enemy movement speed
    public Transform[] points; //array of points for enemy to move between

    void Start()
    {
        sr = GetComponent<SpriteRenderer>(); //get sprite renderer
    }

    void Update()
    {
        //check if enemy reached current point
        if (Vector2.Distance(transform.position, points[i].position) < 0.2f)
        {
            i++;
            if (i == points.Length)
            {
                i = 0; //loop back to first point
            }
        }

        //move enemy between points
        transform.position = Vector2.MoveTowards(transform.position, points[i].position, speed * Time.deltaTime);

        sr.flipX = (transform.position.x - points[i].position.x) < 0f; //flip sprite direction
    }

    public void TakeDamage()
    {
        StartCoroutine(DamageFlash()); //flash red before dying
    }

    private IEnumerator DamageFlash()
    {
        sr.color = Color.red; //flash red
        yield return new WaitForSeconds(0.1f); //small delay
        Destroy(gameObject); //destroy enemy
    }
}

