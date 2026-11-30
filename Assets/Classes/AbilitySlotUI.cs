using UnityEngine;
using UnityEngine.UI;
using TMPro; // Use standard UI.Text if you aren't using TextMeshPro

public class AbilitySlotUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private GameObject emptySlotVisual;

    public void SetupSlot(Ability ability)
    {
        if (ability == null)
        {
            if (iconImage) iconImage.gameObject.SetActive(false);
            if (nameText) nameText.text = "Empty";
            if (costText) costText.text = "";
            if (emptySlotVisual) emptySlotVisual.SetActive(true);
            return;
        }

        if (iconImage)
        {
            iconImage.gameObject.SetActive(true);
            iconImage.sprite = ability.abilityIcon;
        }

        if (nameText) nameText.text = ability.abilityName;

        // Show energy cost (Ultimate is 50, others vary)
        if (costText) costText.text = $"{ability.energyCost} Ond";

        if (emptySlotVisual) emptySlotVisual.SetActive(false);
    }
}
