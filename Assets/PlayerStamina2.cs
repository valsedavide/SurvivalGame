using UnityEngine;

public class PlayerStamina2 : MonoBehaviour
{
    [Header("Stamina Settings")]
    public float maxStamina = 100f;
    [HideInInspector] public float currentStamina;
    public float recoverRate = 1f;
    public float minStaminaToSprint = 10f;
    public float minStaminaToJump = 5f;

    [Header("Modifiers per second")]
    public float walkDrain = 0.5f;
    public float sprintDrain = 2f;
    public float jumpDrain = 5f;
    public float crouchDrain = 0.5f;

    [HideInInspector] public bool canSprint = true;

    // Valore che l'HUD userà per decidere colore pallino
    [HideInInspector] public float instantConsumption = 0f;

    void Start()
    {
        currentStamina = maxStamina;
    }

    void Update()
    {
        HandleRecovery();
        CheckSprintAvailability();

        // Se non si sta consumando nulla, riportiamo a zero pulito
        if (instantConsumption < 0.01f)
            instantConsumption = 0f;
    }

    // Consuma stamina — ritorna true se l'azione è possibile
    public bool UseStamina(float amount)
    {
        if (currentStamina >= amount)
        {
            currentStamina -= amount;

            // Salva il consumo istantaneo corretto
            instantConsumption = amount / Time.deltaTime;

            return true;
        }
        return false;
    }

    private void HandleRecovery()
    {
        if (currentStamina < maxStamina)
        {
            currentStamina += recoverRate * Time.deltaTime;
            currentStamina = Mathf.Min(currentStamina, maxStamina);

            // Quando recupera, instantConsumption deve essere 0
            instantConsumption = 0f;
        }
    }

    private void CheckSprintAvailability()
    {
        canSprint = currentStamina >= minStaminaToSprint;
    }

    // -------------------
    // DRain methods
    // -------------------

    public void DrainWalk()
    {
        float amount = walkDrain * Time.deltaTime;
        UseStamina(amount);
    }

    public void DrainSprint()
    {
        float amount = sprintDrain * Time.deltaTime;
        UseStamina(amount);
    }

    public void DrainJump()
    {
        // Jump è istantaneo → NON dividere per Time.deltaTime
        currentStamina -= jumpDrain;
        instantConsumption = jumpDrain;
    }

    public void DrainCrouch()
    {
        float amount = crouchDrain * Time.deltaTime;
        UseStamina(amount);
    }
}
