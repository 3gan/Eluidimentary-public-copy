using System;
using System.Collections;
using UnityEngine;

public class BasicEnemy : MonoBehaviour
{
    public static event Action<BasicEnemy> OnEnemyKilled;
    public float health, maxHealth;

    [Header("Timer")]
    public Timer timer;
    public float addTime;
    public GameObject addTimeText;

    private void Start()
    {
        health = maxHealth;
    }
    public void TakeDamage(float damageAmount)
    {
        health -= damageAmount;

        if (health <= 0)
        {
            addTimeText.GetComponent<PopupText>().Show();
            Destroy(gameObject);
            OnEnemyKilled?.Invoke(this);
            timer.currentTime += addTime;
        }
    }
}
