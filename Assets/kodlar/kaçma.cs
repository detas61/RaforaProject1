using UnityEngine;
using UnityEngine.SceneManagement;

public class kaçma : MonoBehaviour
{
    [SerializeField] private Vector3 RespwanNoktasi;
    private void OnCollisionEnter(Collision collision)
    {
        
        
        if(collision.gameObject.tag=="Player")
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

    }
}   

