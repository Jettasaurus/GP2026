using UnityEngine;
using UnityEngine.ProBuilder.Shapes;

public class Spinner : MonoBehaviour
{
    public GameObject spinObject;
    public float spinSpeed = 0.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //spins the object on the z axis
        spinObject.transform.Rotate(0, 0, spinSpeed);
    }
}
