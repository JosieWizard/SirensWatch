using UnityEngine;

public class DontFall : MonoBehaviour
{
    public GameObject player;
    void Update()
    {
        if(player.transform.position.y <= -30)
        {
            player.transform.position = new Vector3(0, 5, 0);
        }   
    }
}
