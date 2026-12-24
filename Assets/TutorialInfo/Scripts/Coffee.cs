using UnityEngine;
public class Coffee : MonoBehaviour
{
    public GameManager match;
    double next;
    void OnEnable() => next = Time.timeAsDouble + match.coffeeInterval;
    void Update()
    {
        if (Time.timeScale == 0) return;
        while (Time.timeAsDouble >= next)
        {
            match.AddIncome(match.coffeeIncome);
            next += Mathf.Max(.1f, match.coffeeInterval);
        }
    }
}
