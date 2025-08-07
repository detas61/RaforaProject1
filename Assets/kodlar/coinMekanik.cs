using UnityEngine;

public class coinMekanik : MonoBehaviour
{
    [SerializeField] Vector3 dondurme;
   
    void Update()
    {
        transform.Rotate(dondurme);
    }
}
