using System.Collections.Generic;

namespace AI.Sensors
{
    /// <summary>
    /// Detect data and creates memory based on specific data
    /// </summary>
    public interface ISensor
    {
        public List<Memory> Scan();
        public void Clear();
        public void Enable();
        public void Disable();
    }
}