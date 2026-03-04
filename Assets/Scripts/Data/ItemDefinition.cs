using System;
using System.Collections.Generic;

namespace FactoryIdle.Data
{
    [Serializable]
    public class ItemDefinition
    {
        public int id;
        public string itemName;
        public string itemIconPath;
        public int price;
        public string itemType;
        public bool isFuel;
        public float fuelPower;
        public float fuelDuration;
        public bool isProcessable;
        public string processingType;
        public int resultItemId;
        public float processingTime;
        public List<CraftingMaterial> craftingMaterials = new();
    }

    [Serializable]
    public class CraftingMaterial
    {
        public int itemId;
        public int amount;
    }

    [Serializable]
    public class ItemDefinitionCollection
    {
        public List<ItemDefinition> items = new();
    }
}
