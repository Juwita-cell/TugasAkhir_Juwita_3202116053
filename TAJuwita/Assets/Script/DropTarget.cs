using UnityEngine;
using UnityEngine.EventSystems;

public class DropTarget : MonoBehaviour, IDropHandler
{
    public string correctAnswer;
    public GameManager gameManager;

    public void OnDrop(PointerEventData eventData)
    {
        GameObject dropped = eventData.pointerDrag;

        if (dropped != null)
        {
            if (dropped.name == correctAnswer)
            {
                Debug.Log("Benar!");

                dropped.transform.position = transform.position;

                DragJawabanBenar dragBenar = dropped.GetComponent<DragJawabanBenar>();
                if (dragBenar != null)
                {
                    dragBenar.SetDroppedCorrect();
                }

                // ✅ Ini penting agar pindah scene
                gameManager.OnCorrectAnswer();
            }
            else
            {
                Debug.Log("Salah!");
            }
        }
    }
}
