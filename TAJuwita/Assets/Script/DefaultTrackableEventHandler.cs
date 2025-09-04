using UnityEngine;
using Vuforia;

public class DefaultTrackableHandler : MonoBehaviour
{
    public GameObject model3D;
    public AudioSource suaraSurah;

    public GameObject[] otherObjects;
    public AudioSource[] otherAudios;

    private ObserverBehaviour observer;

    private void Awake()
    {
        observer = GetComponent<ObserverBehaviour>();
        if (observer)
        {
            observer.OnTargetStatusChanged += OnTargetStatusChanged;
        }

        if (model3D != null) model3D.SetActive(false);
        if (suaraSurah != null) suaraSurah.Stop();
    }

    private void OnDestroy()
    {
        if (observer)
        {
            observer.OnTargetStatusChanged -= OnTargetStatusChanged;
        }
    }

    private void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus status)
    {
        if (status.Status == Status.TRACKED || status.Status == Status.EXTENDED_TRACKED)
        {
            OnTrackingFound();
        }
        else
        {
            OnTrackingLost();
        }
    }

    private void OnTrackingFound()
    {
        Debug.Log("tracking found: " + gameObject.name);

        if (model3D != null)
            model3D.SetActive(true);
        if (suaraSurah != null && !suaraSurah.isPlaying)
            suaraSurah.Play();

        // Nonaktifkan objek dan audio milik marker lain
        foreach (var obj in otherObjects)
        {
            if (obj != null)
                obj.SetActive(false);
        }

        foreach (var audio in otherAudios)
        {
            if (audio != null && audio.isPlaying)
                audio.Stop();
        }
    }

    private void OnTrackingLost()
    {
        Debug.Log("Tracking lost: " + gameObject.name);

        if (model3D != null)
            model3D.SetActive(false);
        if (suaraSurah != null)
            suaraSurah.Stop();
    }
}
