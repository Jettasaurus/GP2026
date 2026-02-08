using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public GameObject Player; //allows me to choose what the camera will follow
    public Vector3 offset = new Vector3(0, 6, -7); //can be changed to public when checked

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate() //smooth transition
    {

        transform.position = Player.transform.position + offset; //follows player's position + offset amount
    }
}
