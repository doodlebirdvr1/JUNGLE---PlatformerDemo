using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ironhead.EggVR
{
    public abstract class CameraOverlay : MonoBehaviour
    {
        public Action onFadeStartedEvent;
        public Action onFadeInEvent;
        public Action onFadeOutEvent;

        public virtual void FadeOutCamera(float speed)
        {

        }
        public virtual void FadeInCamera(float speed)
        {
           
        }
    }

}
