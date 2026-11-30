using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class StatHoverTooltip : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [TextArea(2, 4)]
    public string tooltipDescription;

    [Header("Tooltip UI References")]
    public GameObject tooltipPanel;
    public TextMeshProUGUI tooltipText;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (tooltipPanel != null && tooltipText != null)
        {
            tooltipText.text = tooltipDescription;
            tooltipPanel.SetActive(true);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (tooltipPanel != null)
        {
            tooltipPanel.SetActive(false);
        }
    }
}
