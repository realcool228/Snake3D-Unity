using System;
using System.Collections.Generic;

namespace Orchard
{
    public enum State { Playing, Won, Lost }
    public sealed class Round
    {
        public const int Size = 6, Gate = 2, Target = 15;
        public const int East = 1, West = -1, North = Size, South = -Size;
        readonly Random random;
        readonly List<int> body = new List<int> { 14, 13, 12 };
        readonly Queue<int> turns = new Queue<int>();
        int lastQueued = East;
        public int Direction { get; private set; } = East;
        public IReadOnlyList<int> Body => body;
        public int Fruit { get; private set; }
        public int Score => body.Count - 3;
        public State Status { get; private set; }

        public Round(Random random)
        {
            this.random = random;
            Spawn();
        }

        public void Turn(int direction)
        {
            if (Status != State.Playing || turns.Count >= 2 ||
                Math.Abs(direction) == Math.Abs(lastQueued)) return;
            turns.Enqueue(direction);
            lastQueued = direction;
        }

        public void Step()
        {
            if (Status != State.Playing) return;
            if (turns.Count > 0) Direction = turns.Dequeue();
            int head = body[0], next = head + Direction;
            bool crosses = (Direction == East && head % Size == Size - 1) ||
                           (Direction == West && head % Size == 0);
            bool portal = crosses && head / Size == Gate;
            if (portal) next -= Direction * Size;
            bool grows = next == Fruit;
            // A normal move vacates the tail. Portal exits must be clear before entry.
            int occupied = body.Count - (grows || portal ? 0 : 1);
            if ((crosses && !portal) || next < 0 || next >= Size * Size ||
                body.IndexOf(next, 0, occupied) >= 0)
            {
                Status = State.Lost;
                return;
            }
            body.Insert(0, next);
            if (!grows) body.RemoveAt(body.Count - 1);
            else Spawn();
        }

        void Spawn()
        {
            Fruit = -1;
            var free = new List<int>();
            for (int i = 0; i < Size * Size; i++)
            {
                if (i / Size == Gate && (i % Size == 0 || i % Size == Size - 1)) continue;
                if (!body.Contains(i)) free.Add(i);
            }
            if (Score >= Target || free.Count == 0) Status = State.Won;
            else Fruit = free[random.Next(free.Count)];
        }
    }
}
