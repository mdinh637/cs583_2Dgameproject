using UnityEngine;
using System.Collections;

public class RisingLava : MonoBehaviour
{
    private bool rising = false; //check if lava is currently rising
        
    public float riseSpeed = 1f; //how fast the lava rises
    public float startDelay = 3f; //delay before lava starts rising (gives player time to move)

    private void Start()
    {
        StartCoroutine(StartRising()); //start delayed rise coroutine
    }

    private IEnumerator StartRising()
    {
        yield return new WaitForSeconds(startDelay); //wait before rising
        rising = true; //begin rising
    }

    private void Update()
    {
        if (rising)
        {
            //move lava upward at a constant speed
            transform.Translate(Vector2.up * riseSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //if lava touches player, call Dead() to reset game
        if (collision.CompareTag("Player"))
        {
            Player player = collision.GetComponent<Player>();
            if (player != null)
            {
                player.Dead(); //kill player on contact
            }
        }
    }
}

