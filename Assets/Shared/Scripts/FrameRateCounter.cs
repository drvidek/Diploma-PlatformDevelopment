using UnityEngine;
using TMPro;

public class FrameRateCounter : MonoBehaviour
{
    private TextMeshProUGUI label;

    private void Awake()
    {
        label = GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        label.text = Mathf.Round(1f / Time.unscaledDeltaTime).ToString();
    }
}