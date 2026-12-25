using UnityEngine;

public class Coffee : MonoBehaviour
{
    public GameManager match;
    private double nextIncomeTime;

    private void OnEnable()
    {
        nextIncomeTime = Time.timeAsDouble + match.coffeeInterval;
    }

    private void Update()
    {
        if (Time.timeScale == 0)
        {
            return;
        }
        // Если кадр задержался, начисляем доход за каждый прошедший интервал.
        while (Time.timeAsDouble >= nextIncomeTime)
        {
            match.AddIncome(match.coffeeIncome);
            nextIncomeTime += Mathf.Max(.1f, match.coffeeInterval);
        }
    }
}
