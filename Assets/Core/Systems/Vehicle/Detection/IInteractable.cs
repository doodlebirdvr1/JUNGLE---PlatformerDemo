
using UnityEngine;

namespace Interactions
{
    public interface IInteractable : IDetectable
    {
        public void Interact(GameObject  obj);
    }
}