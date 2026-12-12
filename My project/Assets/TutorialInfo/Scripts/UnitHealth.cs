using UnityEngine;

public class UnitHealth : MonoBehaviour
{
    public int maxHealth = 3;

    private int currentHealth;

    void OnEnable()
    {
        currentHealth = maxHealth;
    }

public void TakeDamage(int damage)
{
    if (damage <= 0 || currentHealth <= 0)
        return;

    currentHealth -= damage;

    HitFeedback feedback = GetComponent<HitFeedback>();

    if (feedback != null)
        feedback.PlayHit();

    Debug.Log(
        gameObject.name + " получил урон! HP: "
        + currentHealth + "/" + maxHealth
    );

    if (currentHealth <= 0)
        Die();
}

    void Die()
    {
        Debug.Log(gameObject.name + " погиб!");

        if (CompareTag("Hero"))
        {
            // Герой временно отключается.
            // GameManager заметит его смерть.
            gameObject.SetActive(false);
        }
        else
        {
            // Враги по-прежнему уничтожаются.
            Destroy(gameObject);
        }
    }
}