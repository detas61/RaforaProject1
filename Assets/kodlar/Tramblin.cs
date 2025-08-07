using UnityEngine;

public class Tramblin:MonoBehaviour
{
    [SerializeField] private float ziplatmaGucu = 10f; 
    private void OnCollisionEnter(Collision collision)
    {
        Vector3 yeniHiz;
        yeniHiz = collision.gameObject.GetComponent<Rigidbody>().linearVelocity;
        yeniHiz.y = ziplatmaGucu;
        collision.gameObject.GetComponent<Rigidbody>().linearVelocity = yeniHiz;
    }
}
