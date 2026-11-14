using System;
using System.Runtime.CompilerServices;

namespace NFSRaider.Raider
{
    public class InversionTable
    {
        private const uint Golden = 0x9E3779B1;

        private Slot[] Slots { get; }
        private int Shift { get; }
        private int Mask { get; }

        public int Capacity { get; }

        public InversionTable(int capacity)
        {
            var bits = 4;
            while ((1L << bits) < 2L * capacity)
            {
                bits++;
            }

            Capacity = capacity;
            Shift = 32 - bits;
            Mask = (1 << bits) - 1;
            Slots = new Slot[1 << bits];
        }

        public void Clear()
        {
            Array.Clear(Slots);
        }

        public void Add(uint key, int payload)
        {
            var slot = Home(key);

            while (Slots[slot].Value != 0)
            {
                slot = (slot + 1) & Mask;
            }

            Slots[slot] = new Slot { Key = key, Value = payload + 1 };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int First(uint key)
        {
            return Find(Home(key), key);
        }

        public int Next(int slot, uint key)
        {
            return Find((slot + 1) & Mask, key);
        }

        public int Payload(int slot)
        {
            return Slots[slot].Value - 1;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private int Find(int slot, uint key)
        {
            while (Slots[slot].Value != 0)
            {
                if (Slots[slot].Key == key)
                    return slot;

                slot = (slot + 1) & Mask;
            }

            return -1;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private int Home(uint key)
        {
            return (int)((key * Golden) >> Shift);
        }

        private struct Slot
        {
            public uint Key;
            public int Value;
        }
    }
}
