using UnityEngine;
using Vuforia;

public class TrackableHandlerAlIkhlas : MonoBehaviour
{
    public GameObject modelAlIkhlas;
    public AudioSource audioAlIkhlas;

    private ObserverBehaviour observer;

    private void Awake()
    {
        observer = GetComponent<ObserverBehaviour>();
        if (observer)
        {
            observer.OnTargetStatusChanged += OnTargetStatusChanged;
        }

        if (modelAlIkhlas != null) modelAlIkhlas.SetActive(false);
        if (audioAlIkhlas != null) audioAlIkhlas.Stop();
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
        Debug.Log("Tracking found: AlIkhlas");

        if (modelAlIkhlas != null)
            modelAlIkhlas.SetActive(true);
        if (audioAlIkhlas != null && !audioAlIkhlas.isPlaying)
            audioAlIkhlas.Play();
    }

    private void OnTrackingLost()
    {
        Debug.Log("Tracking lost: AlIKhlas");

        if (modelAlIkhlas != null)
            modelAlIkhlas.SetActive(false);
        if (audioAlIkhlas != null)
            audioAlIkhlas.Stop();
    }
}
