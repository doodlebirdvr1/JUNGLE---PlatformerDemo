using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Vehicle
{
    public enum CarType
    {
        GreenCar,
        Truck,
        RedCar,
        BlueCar,
        GolfCar,
        MonsterTruck,
        LuxuryCar

    }
    public class CarRentersManager : MonoBehaviour
    {
        [SerializeField]
        private List<CarNpcStoreRental> _storeRentals;

        public static CarRentersManager Instance;
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;

            }
            else
            {
                Destroy(this);
            }
        }

        public CarNpcStoreRental GetCarSellerByType(CarType carType)
        {
            return _storeRentals.FirstOrDefault(seller => seller.carType == carType);
        }
    }
}