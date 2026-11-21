using System;
using System.Collections.Generic;

namespace BaristaTrainer
{
    public class ProgressionManager
    {
        public const double MasteryThreshold = 0.95;
        public const int RequiredMasteryCount = 3;

        public decimal Balance { get; private set; }
        public int HighestUnlockedLevel { get; private set; }
        private readonly Dictionary<int, int> _masteryCounts;

        public ProgressionManager(decimal startingBalance = 20.00m)
        {
            Balance = startingBalance;
            HighestUnlockedLevel = 1;
            _masteryCounts = new Dictionary<int, int>();

            for (int level = 1; level <= 8; level++)
            {
                _masteryCounts[level] = 0;
            }
        }

        public bool IsUnlocked(int level)
        {
            return level <= HighestUnlockedLevel;
        }

        public int GetMasteryCount(int level)
        {
            return _masteryCounts.TryGetValue(level, out int count) ? count : 0;
        }

        public bool TryPayForIngredients(decimal cost)
        {
            if (Balance < cost)
            {
                return false;
            }

            Balance -= cost;
            return true;
        }

        public void AddEarnings(decimal amount)
        {
            Balance += amount;
        }

        public void AddEmergencyBailout(decimal amount = 5.00m)
        {
            Balance += amount;
        }

        public bool RecordBrewResult(int level, double overallAccuracy)
        {
            if (overallAccuracy < MasteryThreshold)
            {
                return false;
            }

            if (_masteryCounts[level] < RequiredMasteryCount)
            {
                _masteryCounts[level]++;
            }

            if (_masteryCounts[level] >= RequiredMasteryCount && level == HighestUnlockedLevel && HighestUnlockedLevel < 8)
            {
                HighestUnlockedLevel++;
                return true;
            }

            return false;
        }
    }
}
