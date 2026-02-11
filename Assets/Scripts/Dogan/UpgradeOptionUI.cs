using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeOptionUI : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text upgradeNameText;
    public TMP_Text upgradeDescriptionText;
    public Image upgradeIcon;
    public Button selectButton;

    private UpgradeItem currentUpgrade;
    private System.Action onSelectCallback;

    public void Setup(UpgradeItem upgrade, System.Action onSelect)
    {
        currentUpgrade = upgrade;
        onSelectCallback = onSelect;

        if (upgradeNameText != null)
            upgradeNameText.text = upgrade.itemName;

        if (upgradeDescriptionText != null)
            upgradeDescriptionText.text = $"+{upgrade.baseAmount} {upgrade.stat}";

        if (upgradeIcon != null && upgrade.icon != null)
            upgradeIcon.sprite = upgrade.icon;

        if (selectButton != null)
            selectButton.onClick.AddListener(OnSelect);
    }

    void OnSelect()
    {
        onSelectCallback?.Invoke();
    }
}