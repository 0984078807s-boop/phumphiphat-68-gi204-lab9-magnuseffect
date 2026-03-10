using UnityEngine;
using UnityEngine.InputSystem;

public class TorqueRotate : MonoBehaviour
{
    public float torqueSpeed;

    Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb= GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (Keyboard.current.wKey.isPressed)
        {
            rb.AddTorque(0,0,torqueSpeed);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
