using UnityEngine;

public class CameraFollowing : MonoBehaviour
{
    public Transform player;
    public bool isfollowing = true;

    void Start()
    {
        transform.position = new Vector3(0, 0, -10);
    }
    void LateUpdate()
    {   
       
        if (isfollowing && transform.position.x < 52f)
        {
            transform.position = new Vector3(player.position.x, transform.position.y, -10);
        }
        
    }

    
}
