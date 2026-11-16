using System;
using System.Runtime.CompilerServices;

namespace NFSRaider.Raider.Search
{
    public class InversionTable
    {
        private const uint Golden = 0x9E3779B1;
        private const int FilterBitsPerEntry = 8;

        private Slot[] Slots { get; }
        private ulong[] Filter { get; }
        private int Shift { get; }
        private int FilterShift { get; }
        private int Mask { get; }

        public int Capacity { get; }

        public InversionTable(int capacity)
        {
            var bits = 4;
            while ((1L << bits) < 2L * capacity)
            {
                bits++;
            }

            var filterBits = 6;
            while ((1L << filterBits) < (long)FilterBitsPerEntry * capacity)
            {
                filterBits++;
            }

            Capacity = capacity;
            Shift = 32 - bits;
            FilterShift = 32 - filterBits;
            Mask = (1 << bits) - 1;
            Slots = new Slot[1 << bits];
            Filter = new ulong[1 << (filterBits - 6)];
        }

        public void Clear()
        {
            Array.Clear(Slots);
            Array.Clear(Filter);
        }

        public void Add(uint key, int payload)
        {
            var hash = key * Golden;
            var slot = (int)(hash >> Shift);
            var bit = hash >> FilterShift;
            Filter[bit >> 6] |= 1UL << (int)(bit & 63);

            while (Slots[slot].Value != 0)
            {
                slot = (slot + 1) & Mask;
            }

            Slots[slot] = new Slot { Key = key, Value = payload + 1 };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int First(uint key)
        {
            var hash = key * Golden;
            var bit = hash >> FilterShift;

            if ((Filter[bit >> 6] & (1UL << (int)(bit & 63))) == 0)
                return -1;

            return Find((int)(hash >> Shift), key);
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

        private struct Slot
        {
            public uint Key;
            public int Value;
        }
    }
}
