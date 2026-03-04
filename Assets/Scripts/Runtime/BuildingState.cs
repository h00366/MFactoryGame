using System;
using System.Collections.Generic;

namespace FactoryIdle.Runtime
{
    public enum BuildingType
    {
        None = 0,
        Miner = 1,
        Smelter = 2,
        Crafter = 3
    }

    [Serializable]
    public class BuildingState
    {
        public BuildingType buildingType;
        public int level;
        public bool isEnabled;
        public int targetItemId;
        public float progressTime;
        public Dictionary<int, int> consumedInputSnapshot = new();
    }
}
