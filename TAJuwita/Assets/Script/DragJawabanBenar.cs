using UnityEngine;
using UnityEngine.EventSystems;

public class DragJawabanBenar : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Vector3 startPos;
    private bool droppedCorrect = false;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        startPos = rectTransform.localPosition;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (droppedCorrect) return;
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (droppedCorrect) return;
        rectTransform.anchoredPosition += eventData.delta;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;

        if (!droppedCorrect)
        {
            // Kembali ke posisi semula
            rectTransform.localPosition = startPos;
        }
    }

    public void SetDroppedCorrect()
    {
        droppedCorrect = true;
    }
}
