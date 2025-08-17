using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
   public Image fillImage;
public Text healthText;

private float maxHealth;

public void SetMaxHealth(float maxHealth)
{
    this.maxHealth = maxHealth;
    fillImage.fillAmount = 1f; // Set health bar to full
    healthText.text = maxHealth.ToString();
}

public void SetHealth(float currentHealth)
{
    fillImage.fillAmount = currentHealth / maxHealth;
    healthText.text = currentHealth.ToString();
}  
 
}
