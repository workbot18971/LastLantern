using UnityEngine;

public class PlayerTorchAbility : PlayerAbility
{
    [Header("Torch Settings")]
    [SerializeField] private GameObject torchObject;
    [SerializeField] private bool startActive = false;

    private bool isTorchOn;

    private void Start()
    {
        isTorchOn = startActive;
        if (torchObject != null)
        {
            torchObject.SetActive(isTorchOn);
        }
    }

    protected override void PerformAbilityEffect()
    {
        if (torchObject == null) return;

        isTorchOn = !isTorchOn;
        torchObject.SetActive(isTorchOn);
    }
}