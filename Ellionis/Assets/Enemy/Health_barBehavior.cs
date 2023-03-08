
using UnityEngine;
using UnityEngine.UI;

public class Health_barBehavior : MonoBehaviour
{
    public Slider Slider;
    public Color low;
    public Color high;
    private Vector3 Offset = new Vector3(0, 1.3f, 0);

    public void SetHealth(float health, float maxhealth)
    {
        Slider.gameObject.SetActive(health < maxhealth);
        Slider.value = health;
        Slider.maxValue = maxhealth;
        Slider.fillRect.GetComponentInChildren<Image>().color = Color.Lerp(low, high, Slider.normalizedValue);

    }
    
    
    private void Update()
    {
        if (Camera.main != null)
            Slider.transform.position = Camera.main.WorldToScreenPoint(transform.parent.position + Offset);
    }
}
