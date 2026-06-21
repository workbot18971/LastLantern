using UnityEngine;
using UnityEngine.Rendering.Universal; // Required for Light2D

public class PlayerTorchAbility : PlayerAbility
{
    [Header("Torch Settings")]
    [SerializeField] private GameObject torchObject;
    [SerializeField] private bool startActive = false;

    [Header("Upgrade Settings")]
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private Light2D torchLight;
    [SerializeField] private float baseRadius = 3f;
    [SerializeField] private float upgradedRadius = 6f;

    private bool isTorchOn;

    private void Start()
    {
        if (inventory == null)
        {
            inventory = GetComponentInParent<PlayerInventory>();
        }

        if (torchLight == null && torchObject != null)
        {
            torchLight = torchObject.GetComponentInChildren<Light2D>();
        }

        isTorchOn = startActive;
        if (torchObject != null)
        {
            torchObject.SetActive(isTorchOn);
        }

        ApplyTorchRange();
    }

    protected override void PerformAbilityEffect()
    {
        if (torchObject == null) return;

        isTorchOn = !isTorchOn;
        torchObject.SetActive(isTorchOn);

        if (isTorchOn)
        {
            ApplyTorchRange();
        }
    }

    private void ApplyTorchRange()
    {
        if (torchLight == null) return;

        // Apply the upgraded range if the inventory has the upgrade unlocked
        if (inventory != null && inventory.HasExtendedTorch)
        {
            torchLight.pointLightOuterRadius = upgradedRadius;
        }
        else
        {
            torchLight.pointLightOuterRadius = baseRadius;
        }
    }
}