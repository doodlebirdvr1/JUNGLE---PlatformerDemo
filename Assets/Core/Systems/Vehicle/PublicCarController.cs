using Fusion;

namespace Vehicle
{
    public class PublicCarController : CarController
    {
        private CarNpcStoreRental _carNpcStoreRental;

        public override void Spawned()
        {
            base.Spawned();
            RegisterCarRental();
        }
        public override void Despawned(NetworkRunner runner, bool hasState)
        {
            base.Despawned(runner, hasState);

            if (_carNpcStoreRental != null)
            {
                _carNpcStoreRental.RemoveCar(this);
            }

        }
        private void RegisterCarRental()
        {
            _carNpcStoreRental = CarRentersManager.Instance.GetCarSellerByType(_carType);
            if (_carNpcStoreRental != null)
                _carNpcStoreRental.AddCar(this);
        }

    }
}