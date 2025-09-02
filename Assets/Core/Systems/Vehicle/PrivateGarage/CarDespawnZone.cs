using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Vehicle;

public class CarDespawnZone : MonoBehaviour
{
    public float timeToDestroy = 30f;


    private Dictionary<CarController, float> carTimers = new();

    private void OnTriggerEnter(Collider other)
    {
        CarController car = other.GetComponentInParent<CarController>();
        if (car != null && !carTimers.ContainsKey(car))
        {
            carTimers[car] = 0f;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        CarController car = other.GetComponentInParent<CarController>();
        if (car != null && carTimers.ContainsKey(car))
        {
            carTimers.Remove(car);
        }
    }

    private void Update()
    {
        List<CarController> carsToDestroy = new();

        foreach (var entry in carTimers.ToList())
        {
            CarController car = entry.Key;

            if (car == null)
            {
                carsToDestroy.Add(car);
                continue;
            }

            if (!car.HasDriver)
            {
                carTimers[car] += Time.deltaTime;
                if (carTimers[car] >= timeToDestroy)
                {
                    carsToDestroy.Add(car);
                }
            }
            else
            {
                carTimers[car] = 0f;
            }
        }

        foreach (var car in carsToDestroy)
        {
            carTimers.Remove(car);
            if (car != null)
            {
                car.DestroyCar();
            }
        }
    }
}
