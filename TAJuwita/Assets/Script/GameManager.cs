using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public float delayAfterCorrect = 1f;

    [Tooltip("Isi dengan nama scene terakhir (scene selamat)")]
    public string congratsSceneName = "SceneSelamat";

    public void OnCorrectAnswer()
    {
        Debug.Log("Fungsi OnCorrectAnswer terpanggil"); // Tambahan debug

        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        string nextSceneName = GetSceneNameByIndex(nextSceneIndex);

        if (nextSceneName == congratsSceneName)
        {
            Debug.Log("Pindah ke scene selamat");
            Invoke("LoadCongratsScene", delayAfterCorrect);
        }
        else
        {
            Debug.Log("Pindah ke scene berikutnya: " + nextSceneName);
            Invoke("LoadNextScene", delayAfterCorrect);
        }
    }

    void LoadNextScene()
    {
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        SceneManager.LoadScene(nextSceneIndex);
    }

    void LoadCongratsScene()
    {
        SceneManager.LoadScene(congratsSceneName);
    }

    // Optional: Fungsi bantu untuk validasi nama scene
    string GetSceneNameByIndex(int index)
    {
        if (index >= 0 && index < SceneManager.sceneCountInBuildSettings)
        {
            string path = SceneUtility.GetScenePathByBuildIndex(index);
            string name = System.IO.Path.GetFileNameWithoutExtension(path);
            return name;
        }
        return "";
    }
}
