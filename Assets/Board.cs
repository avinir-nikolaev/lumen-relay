using System;
using System.Collections.Generic;

namespace Lumen
{
    public sealed class Board
    {
        public const int Width = 5;
        public const int Count = Width * Width;
        private readonly Stack<int> history = new Stack<int>();
        public uint Lights { get; private set; }
        public int Moves => history.Count;
        public bool Solved => Lights == 0;

        // A scramble is a sequence of reversible moves, so a solution always exists.
        public Board(params int[] scramble)
        {
            foreach (int index in scramble) Lights ^= Mask(index);
        }

        public bool IsOn(int index) => (Lights & Bit(index)) != 0;

        public void Press(int index)
        {
            Lights ^= Mask(index);
            history.Push(index);
        }

        public void Undo()
        {
            if (history.Count > 0) Lights ^= Mask(history.Pop());
        }

        private static uint Bit(int index)
        {
            if ((uint)index >= Count) throw new ArgumentOutOfRangeException(nameof(index));
            return 1u << index;
        }

        private static uint Mask(int index)
        {
            uint mask = Bit(index);
            if (index % Width > 0) mask |= Bit(index - 1);
            if (index % Width < Width - 1) mask |= Bit(index + 1);
            if (index >= Width) mask |= Bit(index - Width);
            if (index < Count - Width) mask |= Bit(index + Width);
            return mask;
        }
    }
}
