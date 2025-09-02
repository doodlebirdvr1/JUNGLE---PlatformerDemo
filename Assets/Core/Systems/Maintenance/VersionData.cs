using System.Collections.Generic;
using System;
namespace Maintenance
{
    [Serializable]
    public class VersionData
    {
        public List<string> versions = new List<string>();
        public string maintenanceMessage = string.Empty;
    }
}