using UnityEngine;

public class BGMResumer : MonoBehaviour
{
    void Start()
    {
        if (BGMManager.instance == null)
        {
            Debug.LogWarning("BGMManager instance is NULL!");
        }
        else
        {
            Debug.Log("Melanjutkan BGM");
            BGMManager.instance.ResumeBGM();
        }
    }
}
