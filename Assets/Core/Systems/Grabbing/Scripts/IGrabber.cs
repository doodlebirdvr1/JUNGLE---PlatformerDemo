using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Interactions
{
    /// <summary>
    /// Base interface for a grabber,  part of the <see cref="Interactions"/> system, mainly used with <see cref="IGrabbable"/>
    /// </summary>
    public interface IGrabber
    {
        public GrabAnchorID anchorID {  get; }
        public Transform grabTransform {  get; }
        public NetworkObject NetworkObject { get; }
        public void Release();
    }
}