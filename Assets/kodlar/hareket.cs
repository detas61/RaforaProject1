using UnityEngine;

public class hareket:MonoBehaviour
{
    [SerializeField] private float hiz = 0.01f;
    [SerializeField] Transform cameraTransform;
    Rigidbody rb;


    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
            
        if (Input.GetKey(KeyCode.W))
        {
            Vector3 hareketYonu = cameraTransform.forward;
            hareketYonu.y = 0f;
            rb.AddForce(hareketYonu);
        }
        if (Input.GetKey(KeyCode.S))
        {

            Vector3 hareketYonu = -cameraTransform.forward;
            hareketYonu.y = 0f;
            rb.AddForce(hareketYonu);
        }
        if (Input.GetKey(KeyCode.A))
        {
            Vector3 hareketYonu = -cameraTransform.right;
            hareketYonu.y = 0f;
            rb.AddForce(hareketYonu);
        }
        if (Input.GetKey(KeyCode.D))
        { 
            Vector3 hareketYonu = cameraTransform.right;
            hareketYonu.y = 0f;
            rb.AddForce(hareketYonu);
        }

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag=="speedBoost")
        {
            hiz *= (1.5f);
            Destroy(other.gameObject);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "speedBoost")
        {
            hiz *= (1.5f);
        }
    }
}
