using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StaminaHUD2 : MonoBehaviour
{
    [Header("References")]
    public PlayerStamina2 playerStamina;
    public Image staminaCircle;         // Cerchio principale
    public TMP_Text letterDisplay;      // Lettera S al centro (TMP)

    [Header("Colors")]
    public Color low = Color.green;
    public Color medium = Color.yellow;
    public Color high = Color.red;

    [Header("Thresholds")]
    public float lowThreshold = 1f;
    public float mediumThreshold = 2f;

    void Awake()
    {
        if (!playerStamina)
            playerStamina = FindFirstObjectByType<PlayerStamina2>();
    }

    void Update()
    {
        if (!playerStamina) return;
        if (!staminaCircle || !letterDisplay) return;

        // Aggiorna cerchio stamina
        staminaCircle.fillAmount = playerStamina.currentStamina / playerStamina.maxStamina;

        // Consumo istantaneo
        float drain = playerStamina.instantConsumption;

        // Colore della lettera
        if (drain < lowThreshold)
            letterDisplay.color = low;
        else if (drain < mediumThreshold)
            letterDisplay.color = medium;
        else
            letterDisplay.color = high;
    }
}
