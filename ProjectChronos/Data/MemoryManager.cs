using System;
using System.Collections.Generic;

namespace ProjectChronos.Data
{
    public class MemoryManager
    {
        public Dictionary<int, MemorySlot> Ram { get; set; } = new Dictionary<int, MemorySlot>();

        public void Write(int slotIdentifier, string description, string value)
        {
            Ram[slotIdentifier] = new MemorySlot(description, value);
        }

        public MemorySlot Read(int slotIdentifier)
        {
            return Ram.TryGetValue(slotIdentifier, out MemorySlot slot) ? slot : null;
        }

        public void Add(int sourceSlot1, int sourceSlot2, int destinationSlot)
        {
            var slot1 = Read(sourceSlot1);
            var slot2 = Read(sourceSlot2);

            if (slot1 == null || slot2 == null)
            {
                throw new Exception("One of the source slots does not exist.");
            }

            // Combine descriptions and values from both slots
            var combinedDescription = slot1.Description + " + " + slot2.Description;
            var combinedValue = slot1.Value + slot2.Value;

            Write(destinationSlot, combinedDescription, combinedValue);
        }
    }

    public class MemorySlot
    {
        public string Description { get; set; }
        public string Value { get; set; }

        public MemorySlot(string description, string value)
        {
            Description = description;
            Value = value;
        }
    }
}
