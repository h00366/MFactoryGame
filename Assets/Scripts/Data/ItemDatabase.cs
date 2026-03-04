using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace FactoryIdle.Data
{
    public class ItemDatabase : MonoBehaviour
    {
        private readonly Dictionary<int, ItemDefinition> itemsById = new();

        private void Awake()
        {
            LoadItems();
        }

        public ItemDefinition GetItem(int id)
        {
            itemsById.TryGetValue(id, out ItemDefinition item);
            return item;
        }

        public IReadOnlyCollection<ItemDefinition> GetAllItems()
        {
            return itemsById.Values;
        }

        public List<ItemDefinition> GetProcessableItems(string processingType)
        {
            return itemsById.Values
                .Where(item => item.isProcessable && item.processingType == processingType)
                .ToList();
        }

        private void LoadItems()
        {
            itemsById.Clear();

            TextAsset jsonAsset = Resources.Load<TextAsset>("items");
            if (jsonAsset == null)
            {
                Debug.LogError("ItemDatabase could not find Resources/items.json");
                return;
            }

            ItemDefinitionCollection collection = JsonUtility.FromJson<ItemDefinitionCollection>(jsonAsset.text);
            if (collection?.items == null)
            {
                Debug.LogError("ItemDatabase failed to parse items.json");
                return;
            }

            foreach (ItemDefinition item in collection.items)
            {
                itemsById[item.id] = item;
            }
        }
    }
}
