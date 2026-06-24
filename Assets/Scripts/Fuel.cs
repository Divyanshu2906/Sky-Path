using UnityEngine;
using UnityEngine.UI;

public class FuelSystem : MonoBehaviour
{
    public float maxFuel = 100f;
    public float currentFuel;
    public float consumptionRate = 20f; // fuel per second
    public float refillRate = 10f;      // fuel per second

    public Slider fuelBar;

    void Start()
    {
        currentFuel = maxFuel;
        if (fuelBar != null)
        {
            fuelBar.maxValue = maxFuel;
            fuelBar.value = currentFuel;
        }
    }

    void Update()
    {
        HandleFuel();
        UpdateFuelBar();
    }

    void HandleFuel()
    {
        if (Input.GetKey(KeyCode.Space) && currentFuel > 0)
        {
            currentFuel -= consumptionRate * Time.deltaTime;
            currentFuel = Mathf.Clamp(currentFuel, 0f, maxFuel);
        }
        else
        {
            currentFuel += refillRate * Time.deltaTime;
            currentFuel = Mathf.Clamp(currentFuel, 0f, maxFuel);
        }
    }

    void UpdateFuelBar()
    {
        if (fuelBar != null)
        {
            fuelBar.value = currentFuel;
        }
    }

    public bool HasFuel()
    {
        return currentFuel > 0f;
    }
}
