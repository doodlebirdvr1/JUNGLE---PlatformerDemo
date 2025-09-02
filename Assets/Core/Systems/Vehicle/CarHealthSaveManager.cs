using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Vehicle;

public static class CarHealthSaveManager
{
    public static void Save(CarType carType, float hp)
    {
        PlayerPrefs.SetFloat(carType.ToString() + "hp", hp);
    }

    public static float Load(CarType carType, float defaultHp)
    {
        return PlayerPrefs.GetFloat(carType.ToString() + "hp", defaultHp);
    }
}
