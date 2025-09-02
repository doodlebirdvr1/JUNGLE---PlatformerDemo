using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WantedSystem
{
    public interface IWanted
    {
        public const int MAX_WANTED_LEVEL = 100;
        public const int MIN_WANTED_LEVEL = 0;

        public int meterLevel { get; }
        public IWantedUpdateHandler wantedUpdateHandler { get; }
    }
}
