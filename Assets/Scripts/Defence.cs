using System;

namespace Shahanshah
{
    // One deterministic decision per turn. The renderer never awards coins.
    [Serializable]
    public sealed class Defence
    {
        public const int Limit = 4;
        static readonly int[,] Waves = {
            {4,1,1}, {1,4,2}, {2,2,5}, {5,3,2},
            {3,5,3}, {4,3,6}, {5,4,4}, {4,7,4}
        };
        public int version = 1, turn, coins = 3, lives = 3, guard, lastLoss;
        public int[] ranks = {1,1,1};

        public int Count => Waves.GetLength(0);
        public bool Ended => lives <= 0 || turn >= Count;
        public bool Won => turn == Count && lives > 0;
        public int Attack(int lane) => Ended ? 0 : Waves[turn, lane];
        public int DefenceAt(int lane) => ranks[lane] + (guard == lane ? 3 : 0);
        public int Cost(int lane) => ranks[lane] + 1;
        public bool CanBuild(int lane) => !Ended && lane >= 0 && lane < 3 &&
            ranks[lane] < Limit && coins >= Cost(lane);

        public bool Build(int lane)
        {
            if (!CanBuild(lane)) return false;
            coins -= Cost(lane);
            ranks[lane]++;
            return true;
        }

        public bool Deploy(int lane)
        {
            if (Ended || lane < 0 || lane > 2) return false;
            guard = lane;
            return true;
        }

        public bool Resolve()
        {
            if (Ended) return false;
            lastLoss = 0;
            for (int i = 0; i < 3; ++i)
                if (Attack(i) > DefenceAt(i)) lastLoss++;
            lives = Math.Max(0, lives - lastLoss);
            coins += lastLoss == 0 ? 4 : 2;
            turn++;
            return true;
        }

        public bool Valid()
        {
            if (version != 1 || turn < 0 || turn > Count || lives < 0 || lives > 3 ||
                guard < 0 || guard > 2 || lastLoss < 0 || lastLoss > 3 ||
                ranks == null || ranks.Length != 3 || coins < 0) return false;
            int total = coins;
            foreach (int level in ranks)
            {
                if (level < 1 || level > Limit) return false;
                total += level * (level + 1) / 2 - 1;
            }
            return total >= 3 + turn * 2 && total <= 3 + turn * 4;
        }
    }
}
