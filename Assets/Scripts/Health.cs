using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    [SerializeField]
    private Slider healthSlider;
    [SerializeField]
    private UnityEvent onDeath;
    [SerializeField]
    private UnityEvent onTakeDamage;
    [SerializeField]
    private LossHealthEvent[] lossHealthEvents;
    private float currentHealth;
    private float maxHealth;
    public bool IsDead => currentHealth <= 0;
    public void SetMaxHealth(float health)
    {
        maxHealth = health;
    }
    public void Initialize()
    {
        InitializeLossHealthEvents();
        currentHealth = maxHealth;
        UpdateHealthSlider();
    }
    private void UpdateHealthSlider()
    {
        healthSlider.value = currentHealth / maxHealth;
    }
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        onTakeDamage?.Invoke();
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            onDeath?.Invoke();
        }
        UpdateHealthSlider();
        CheckLossHealthEvents();
    }
    public void CheckLossHealthEvents()
    {
        foreach (var lossHealthEvent in lossHealthEvents)
        {
            if (!lossHealthEvent.hasTriggered && 
            currentHealth / maxHealth <= lossHealthEvent.healthPercentage)
            {
                lossHealthEvent.hasTriggered = true;
                lossHealthEvent.onHealthLost?.Invoke();
            }
        }
    }
    public void InitializeLossHealthEvents()
    {
        foreach (var lossHealthEvent in lossHealthEvents)
        {
            lossHealthEvent.hasTriggered = false;
        }
    }
}
[System.Serializable]
public class LossHealthEvent
{
    [Range(0f, 1f)]
    public float healthPercentage;
    public UnityEvent onHealthLost;
    [HideInInspector]
    public bool hasTriggered;
}
