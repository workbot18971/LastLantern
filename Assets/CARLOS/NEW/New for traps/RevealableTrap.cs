using UnityEngine;

public class RevealableTrap : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private SpriteRenderer trapSprite;

    [Header("Materials")]
    [SerializeField] private Material litMaterial;   // Used when hidden in the dark
    [SerializeField] private Material unlitMaterial; // Used to make it glow/visible in the dark

    [Header("Colors")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color revealedColor = Color.red;

    private void OnEnable()
    {
        PlayerTrapRevealAbility.OnTrapRevealToggled += HandleTrapReveal;
        // Initialize as hidden (lit material, normal color)
        HandleTrapReveal(false);
    }

    private void OnDisable()
    {
        PlayerTrapRevealAbility.OnTrapRevealToggled -= HandleTrapReveal;
    }

    private void HandleTrapReveal(bool isRevealed)
    {
        if (trapSprite == null) return;

        if (isRevealed)
        {
            // Switch to unlit material so it ignores the dark, and turn it red
            trapSprite.material = unlitMaterial;
            trapSprite.color = revealedColor;
        }
        else
        {
            // Switch back to lit material (goes dark) and restore normal color
            trapSprite.material = litMaterial;
            trapSprite.color = normalColor;
        }
    }
}