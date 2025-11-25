using System;
using ActionController.Scripts;
using UnityEngine;
using UnityEngine.UI;

public class UIAbilityIndicatorsUnavailable : MonoBehaviour
{
    [SerializeField] private PlayerAbilities playerAbilities;

    [SerializeField] private Color availableColor = new Color(255, 255, 255, 255);
    [SerializeField] private Color unavailableColor = new Color(255, 0, 0, 255);

    [SerializeField] private Image enabledImage;
    [SerializeField] private Image disabledImage;

    private void Start()
    {
        if (!playerAbilities)
            playerAbilities = FindFirstObjectByType<PlayerAbilities>();
    }

    private void Update()
    {
        if (playerAbilities.enabled)
        {
            enabledImage.color = availableColor;
            disabledImage.color = availableColor;
        }
        else
        {
            enabledImage.color = unavailableColor;
            disabledImage.color = unavailableColor;
        }
    }
}
