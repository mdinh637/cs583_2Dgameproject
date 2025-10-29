using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        //check if hitbox touches an enemy
        if (other.CompareTag("Enemy"))
        {
            //call enemy's function that makes them take damage
            other.GetComponent<GroundEnemy>().TakeDamage();
        }
    }
}
