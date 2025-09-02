using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Maintenance
{
    public enum VersionState
    {
        Pending = -1,
        Confirmed = 1,
        Declined = 2,
        Unknown = 3,
    }
}