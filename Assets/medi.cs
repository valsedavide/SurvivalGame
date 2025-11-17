using UnityEngine;
using UnityEngine.UI;

public class StaminaHUD : MonoBehaviour
{
    [Header("Player Stamina Reference")]
    public PlayerStamina2 playerStamina2; // Riferimento allo script della stamina

    [Header("HUD Settings")]
    public float size = 100f; // Diametro barra circolare
    public Color lowColor = Color.green;
    public Color mediumColor = Color.yellow;
    public Color highColor = Color.red;

    private Canvas canvas;
    private Image staminaBar;
    private Image consumptionIndicator;

    void Awake()
    {
        if (playerStamina2 == null)
        {
            Debug.LogWarning("Assegna PlayerStamina2 nello inspector di StaminaHUD!");
        }

        // Crea Canvas se non presente
        canvas = new GameObject("StaminaCanvas").AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.gameObject.AddComponent<CanvasScaler>();
        canvas.gameObject.AddComponent<GraphicRaycaster>();

        // Crea barra circolare
        GameObject barGO = new GameObject("StaminaBar");
        barGO.transform.SetParent(canvas.transform);
        staminaBar = barGO.AddComponent<Image>();
        staminaBar.rectTransform.sizeDelta = new Vector2(size, size);
        staminaBar.rectTransform.anchorMin = new Vector2(0, 0);
        staminaBar.rectTransform.anchorMax = new Vector2(0, 0);
        staminaBar.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        staminaBar.rectTransform.anchoredPosition = new Vector2(size / 2 + 10, size / 2 + 10); // basso a sinistra
        staminaBar.type = Image.Type.Filled;
        staminaBar.fillMethod = Image.FillMethod.Radial360;
        staminaBar.fillOrigin = (int)Image.Origin360.Top;
        staminaBar.fillClockwise = true;
        staminaBar.fillAmount = 1f;
        staminaBar.color = Color.white;
        staminaBar.material = new Material(Shader.Find("UI/Default"));

        // Crea pallino consumo istantaneo
        GameObject dotGO = new GameObject("ConsumptionDot");
        dotGO.transform.SetParent(barGO.transform);
        consumptionIndicator = dotGO.AddComponent<Image>();
        consumptionIndicator.rectTransform.sizeDelta = new Vector2(size / 6, size / 6);
        consumptionIndicator.rectTransform.anchoredPosition = Vector2.zero;
        consumptionIndicator.color = lowColor;
        consumptionIndicator.material = new Material(Shader.Find("UI/Default"));
    }

    void Update()
    {
        if (playerStamina2 == null) return;

        // Aggiorna barra in base alla stamina corrente
        staminaBar.fillAmount = playerStamina2.currentStamina / playerStamina2.maxStamina;

        // Aggiorna colore pallino in base al consumo istantaneo
        float consumption = playerStamina2.instantConsumption; // Assicurati che PlayerStamina2 calcoli questa variabile

        if (consumption < 1f)
            consumptionIndicator.color = lowColor;
        else if (consumption < 2f)
            consumptionIndicator.color = mediumColor;
        else
            consumptionIndicator.color = highColor;
    }
}

