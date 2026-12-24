using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeCard : MonoBehaviour
{
    public Button button;
    public Image icon;
    public TextMeshProUGUI title;
    public TextMeshProUGUI description;

    public void Show(Upgrade upgrade, Action<Upgrade> onPicked)
    {
        title.text = upgrade.displayName;
        description.text = upgrade.description;
        icon.sprite = upgrade.icon;
        icon.enabled = upgrade.icon != null;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onPicked(upgrade));
    }
}
