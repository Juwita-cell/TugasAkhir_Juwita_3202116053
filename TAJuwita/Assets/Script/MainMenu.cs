using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void KameraAR()
    {
        SceneManager.LoadScene("KameraAR");
    }

    public void Kuis()
    {
        SceneManager.LoadScene("Kuis");
    }

    public void Tentang()
    {
        SceneManager.LoadScene("Tentang");
    }

    public void Pengaturan()
    {
        SceneManager.LoadScene("Pengaturan");
    }

    public void TombolKeluar()
    {
        Application.Quit();
        Debug.Log("Game Closed");
    }
}
