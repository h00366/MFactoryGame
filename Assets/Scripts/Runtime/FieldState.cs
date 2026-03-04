using System;
using System.Collections.Generic;

namespace FactoryIdle.Runtime
{
    [Serializable]
    public class FieldState
    {
        public Dictionary<int, long> FieldInventory = new();
        public List<BuildingState> Buildings = new();
        public float lastSimulatedAt;

        public void Add(int itemId, long quantity)
        {
            long currentAmount = Get(itemId);
            FieldInventory[itemId] = currentAmount + quantity;
        }

        public long Get(int itemId)
        {
            return FieldInventory.TryGetValue(itemId, out long quantity) ? quantity : 0;
        }

        public void Set(int itemId, long quantity)
        {
            FieldInventory[itemId] = quantity;
        }
    }
}
