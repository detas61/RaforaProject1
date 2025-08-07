using UnityEngine;

public class CoinManager:MonoBehaviour
{
    [SerializeField] private int altinSayisi = 0;
  
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("coin"))
        {
            altinSayisi++;
            Destroy(other.gameObject);
        }
    }
}


