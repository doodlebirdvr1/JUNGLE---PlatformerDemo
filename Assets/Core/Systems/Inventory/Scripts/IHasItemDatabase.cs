using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Inventories
{
    public interface IHasItemDatabase
    {
        public void Initalize(ItemDatabase itemDatabase);
    }
}