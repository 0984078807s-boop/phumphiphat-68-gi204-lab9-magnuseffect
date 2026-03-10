using UnityEngine;
using UnityEngine.InputSystem;

public class ball : MonoBehaviour
{
    [SerializeField] public float kickForce = 0f;
    [SerializeField] public float SpinAmount = 0f;
    [SerializeField] public float MagnuStrength = 0.5f;
    private bool isShot = false;
    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb  = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && !isShot)
        {
            rb.AddForce(Vector3.forward * kickForce, ForceMode.Impulse);
            rb.AddTorque(Vector3.up * SpinAmount);
            isShot = true;
            
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (!isShot) return;
        {
            Vector3 velocity = rb.linearVelocity;
            Vector3 Spin = rb.angularVelocity;
            Vector3 MagnusForce = MagnuStrength * Vector3.Cross(Spin, velocity);
            rb.AddForce(MagnusForce);
        }
    }
}
