using UnityEngine;
using System.Collections;

public class BGMKiller : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(KillBGM());
    }

    IEnumerator KillBGM()
    {
        yield return new WaitForSeconds(0.1f); // delay agar BGMManager sempat muncul

        GameObject bgm = GameObject.FindWithTag("bgm");
        if (bgm != null)
        {
            AudioSource audio = bgm.GetComponent<AudioSource>();
            if (audio != null && audio.isPlaying)
            {
                audio.Pause(); // bisa diganti Stop() kalau ingin matikan total
                Debug.Log("bgm paused by BGMKiller");
            }
        }
        else
        {
            Debug.LogWarning("bgm not found!");
        }
    }
}
