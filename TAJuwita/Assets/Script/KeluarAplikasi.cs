using UnityEngine;

public class KeluarAplikasi : MonoBehaviour
{
    public void Keluar()
    {
        Debug.Log("Aplikasi keluar...");
        Application.Quit();

        // Jika dijalankan di editor (tidak akan menutup editor tapi memberi log)
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
