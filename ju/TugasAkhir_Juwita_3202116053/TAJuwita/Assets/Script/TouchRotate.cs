using UnityEngine;

public class TouchRotate : MonoBehaviour
{
    public float rotationSpeed = 0.2f;
    public float zoomSpeed = 0.01f;
    public float minScale = 0.5f;
    public float maxScale = 2.0f;

    private Vector2 prevTouchPos1;
    private Vector2 prevTouchPos2;

    void Update()
    {
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Moved)
            {
                float rotationX = touch.deltaPosition.x * rotationSpeed;
                transform.Rotate(Vector3.up, -rotationX, Space.World);
            }
        }
        else if (Input.touchCount == 2)
        {
            Touch touch1 = Input.GetTouch(0);
            Touch touch2 = Input.GetTouch(1);

            Vector2 touch1PrevPos = touch1.position - touch1.deltaPosition;
            Vector2 touch2PrevPos = touch2.position - touch2.deltaPosition;

            float prevTouchDeltaMag = (touch1PrevPos - touch2PrevPos).magnitude;
            float currentTouchDeltaMag = (touch1.position - touch2.position).magnitude;

            float deltaMagnitudeDiff = currentTouchDeltaMag - prevTouchDeltaMag;

            float scaleFactor = 1 + deltaMagnitudeDiff * zoomSpeed;
            Vector3 newScale = transform.localScale * scaleFactor;

            // Batasi agar tidak terlalu kecil atau besar
            newScale = Vector3.Max(newScale, Vector3.one * minScale);
            newScale = Vector3.Min(newScale, Vector3.one * maxScale);

            transform.localScale = newScale;
        }
    }
}
