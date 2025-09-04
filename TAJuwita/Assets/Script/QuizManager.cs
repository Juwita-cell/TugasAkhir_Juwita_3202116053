using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class QuizManager : MonoBehaviour
{
    public static QuizManager Instance;

    private List<string> quizScenes = new List<string>() 
    { "Kuis", "Kuis 2", "Kuis 3", "Kuis 4", "Kuis 5", "Kuis 6", "Kuis 7" };

    private Queue<string> quizQueue = new Queue<string>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            ShuffleScenes();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void StartRandomQuiz()
    {
        if (quizQueue.Count == 0)
        {
            ShuffleScenes(); // semua soal habis → acak ulang
        }

        string nextQuiz = quizQueue.Dequeue();
        Debug.Log("Muat Scene: " + nextQuiz); // cek di Console
        SceneManager.LoadScene(nextQuiz);
    }

    private void ShuffleScenes()
    {
        List<string> temp = new List<string>(quizScenes);

        // Fisher-Yates shuffle
        for (int i = 0; i < temp.Count; i++)
        {
            int rand = Random.Range(i, temp.Count);
            string tmp = temp[i];
            temp[i] = temp[rand];
            temp[rand] = tmp;
        }

        quizQueue = new Queue<string>(temp);
    }
}
