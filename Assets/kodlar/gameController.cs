using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class gameController : MonoBehaviour
{
    
    public void OnTriggerEnter(Collider other)
    {
        if (other.tag == "finishPosition")
        {
            Debug.Log("Finish Position'a ulaþýldý!");
            SceneManager.LoadScene("Level3");
        }
        if (other.tag == "finishPosition2")
        {
            Debug.Log("Finish Position'a ulaþýldý!");
            SceneManager.LoadScene("mainMenu");
        }
    }
    
    public void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.tag == "finishPosition")
        {
            Debug.Log("Finish Position'a ulaþýldý!");
            SceneManager.LoadScene("Level3");
        }
        if (collision.collider.tag == "finishPosition2")
        {
            Debug.Log("Finish Position'a ulaþýldý!");
            SceneManager.LoadScene("mainMenu");
        }
    }
    
    public void anaMenuyeDon()
    {
        SceneManager.LoadScene("mainMenu");
    }
}
