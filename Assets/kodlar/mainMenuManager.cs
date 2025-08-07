using UnityEngine;
using UnityEngine.SceneManagement;

public class mainMenuManager:MonoBehaviour
{
    private void Start()
    {
        Fonksiyon1();
    }
    public void Fonksiyon1()
    {
        Debug.Log("Fonksiyon 1 Çalýþtý");
    }
    public void PlayButtonFonk()
    {
        SceneManager.LoadScene("Level2");
    }
    public void QuitButtonFonk()
    {
        Debug.Log("Oyundan Çýkýlýyor");
        Application.Quit();
    }
}
