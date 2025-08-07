using UnityEngine;

public class kameraTakip:MonoBehaviour
{
    [SerializeField] private Transform hedef;
    [SerializeField] private Vector3 offset = new Vector3(0, 5, -10);
    [SerializeField] private float takipHizi = 2f;
    private void Start()
    {
        
    }
    private void Update()
    {
        Vector3 HedefPozisyon = hedef.position + offset;
        transform.position = Vector3.Lerp(transform.position, HedefPozisyon, Time.deltaTime * takipHizi);

    }

}
