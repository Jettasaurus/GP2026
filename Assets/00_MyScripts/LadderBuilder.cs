using UnityEngine;

public class LadderBuilder : MonoBehaviour
{
    public Rigidbody ladderPrefab;
    public KeyCode buildKey = KeyCode.B;
    private float height = +5.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(buildKey))
        {
            Rigidbody clone;
            clone = Instantiate(ladderPrefab, new Vector3(0, height, 0), Quaternion.identity); 
        }
    }
}
