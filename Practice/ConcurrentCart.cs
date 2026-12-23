using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;


namespace Practice
{
    public class ConcurrentCart
    {
        private ConcurrentDictionary<string, int> _item = new ConcurrentDictionary<string, int>();

        public void AddOrUpdateItem(string item, int quantity)
        {
            _item.AddOrUpdate(item, quantity, (key, oldValue) => oldValue + quantity);
            Console.WriteLine($"item: {item} and add Quantity:{quantity}");
        }

        public int GetItemQuantity(string item)
        {
            return _item.TryGetValue(item, out int quantity) ? quantity : 0;
        }

        public bool RemoveItem(string item)
        {
            return _item.TryRemove(item, out _);
        }
    }
}
