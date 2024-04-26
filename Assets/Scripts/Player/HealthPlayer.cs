using System;using UnityEngine;
using UnityEngine.UI;

public class HealthPlayer : MonoBehaviour
{
    public float maxHealth = 100;
    [HideInInspector] public float currentHealth;
    [SerializeField] Slider healthSlider;

    void Start()
    {
        currentHealth = maxHealth;
    }
    private void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            TakeDamage(10);
        }
        if (Input.GetKeyDown(KeyCode.L))
        {
            Heal(10);
        }
    }
    private void FixedUpdate()
    {
        healthSlider.value = Mathf.Lerp(healthSlider.value, currentHealth, Time.deltaTime);
    }
    public void TakeDamage(float damageAmount)
    {
        currentHealth -= damageAmount;
        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            Hit();
        }
    }

    void Hit()
    {
        Debug.Log("hit");
    }
    void Die()
    {
        Debug.Log("die");
    }

    public void Heal(float healAmount)
    {
        currentHealth += healAmount;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }
}
