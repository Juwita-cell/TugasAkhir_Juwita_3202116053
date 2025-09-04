using UnityEngine;
using UnityEngine.UI;

public class SliderPengaturan : MonoBehaviour
{
    public Slider volumeSlider;

    void Start()
    {
        // Set nilai slider dari volume BGM saat ini
        if (BGMManager.instance != null)
            volumeSlider.value = BGMManager.instance.GetVolume();

        // Tambahkan listener
        volumeSlider.onValueChanged.AddListener(delegate { UbahVolume(); });
    }

    public void UbahVolume()
    {
        if (BGMManager.instance != null)
            BGMManager.instance.SetVolume(volumeSlider.value);
    }
}
