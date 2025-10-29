using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public Transform player; //reference player position

    //so that camera follows player
    private void Update()
    {
        if (player == null) return; //in case player is not found/destroyed

        //update camera position to follow player position
        transform.position = new Vector3(player.position.x, player.position.y, transform.position.z);
    }
}
