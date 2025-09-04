using UnityEngine;
using Vuforia;

public class TrackableHandlerAnNas : MonoBehaviour
{
    public GameObject modelAnNas;
    public AudioSource audioAnNas;

    private ObserverBehaviour observer;

    private void Awake()
    {
        observer = GetComponent<ObserverBehaviour>();
        if (observer)
        {
            observer.OnTargetStatusChanged += OnTargetStatusChanged;
        }

        if (modelAnNas != null) modelAnNas.SetActive(false);
        if (audioAnNas != null) audioAnNas.Stop();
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
        Debug.Log("Tracking found: AnNas");

        if (modelAnNas != null)
            modelAnNas.SetActive(true);
        if (audioAnNas != null && !audioAnNas.isPlaying)
            audioAnNas.Play();
    }

    private void OnTrackingLost()
    {
        Debug.Log("Tracking lost: AnNas");

        if (modelAnNas != null)
            modelAnNas.SetActive(false);
        if (audioAnNas != null)
            audioAnNas.Stop();
    }
}
