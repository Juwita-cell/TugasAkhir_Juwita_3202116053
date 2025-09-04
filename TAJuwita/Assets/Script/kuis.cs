using UnityEngine;
using UnityEngine.SceneManagement;

public class Kuis : MonoBehaviour
{
   
     public void Hyperlink()
    {
        // Panggil QuizManager untuk masuk ke scene kuis acak
        QuizManager.Instance.StartRandomQuiz();
    }

}
