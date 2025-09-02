using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Localization
{
    public interface ILocalizable
    {
        public void Register();
        public void Unregister();
        public void UpdateContent();

    }
}