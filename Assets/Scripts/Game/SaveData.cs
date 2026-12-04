using System;

namespace ChickenOmelette.Core
{
    [Serializable]
    public class SaveData
    {
        public const int CurrentVersion = 1;

        public int version = CurrentVersion;
        public int levelIndex = 1;
        public int roundIndex = 1;
        public int score;
        public int lives = 3;
        public int missiles = 2;
        public int powerLevel = 1;
        public int foodProgress;

        public bool IsValid => version == CurrentVersion && levelIndex >= 1 && roundIndex >= 1;

        public static SaveData Create(RunState run, int levelIndex, int roundIndex)
        {
            return new SaveData
            {
                levelIndex = levelIndex,
                roundIndex = roundIndex,
                score = run.score,
                lives = run.lives,
                missiles = run.missiles,
                powerLevel = run.powerLevel,
                foodProgress = run.foodProgress
            };
        }

        public RunState ToRunState()
        {
            return new RunState
            {
                hasCarry = true,
                score = score,
                lives = lives,
                missiles = missiles,
                powerLevel = powerLevel,
                foodProgress = foodProgress
            };
        }

        public void Sanitize()
        {
            score = Math.Max(0, score);
            lives = Math.Max(1, lives);
            missiles = Math.Max(0, missiles);
            powerLevel = Math.Max(1, powerLevel);
            foodProgress = Math.Max(0, foodProgress);
        }
    }
}