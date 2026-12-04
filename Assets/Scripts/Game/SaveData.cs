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

        public bool hasLevelStart;
        public int startScore;
        public int startMissiles;
        public int startPower = 1;
        public int startFood;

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

        public void SetLevelStart(RunState start)
        {
            hasLevelStart = start != null && start.hasCarry;
            if (!hasLevelStart)
            {
                return;
            }

            startScore = start.score;
            startMissiles = start.missiles;
            startPower = start.powerLevel;
            startFood = start.foodProgress;
        }

        public RunState LevelStartToRunState()
        {
            if (!hasLevelStart)
            {
                return ToRunState();
            }

            return new RunState
            {
                hasCarry = true,
                score = startScore,
                lives = lives,
                missiles = startMissiles,
                powerLevel = startPower,
                foodProgress = startFood
            };
        }

        public void Sanitize()
        {
            score = Math.Max(0, score);
            lives = Math.Max(1, lives);
            missiles = Math.Max(0, missiles);
            powerLevel = Math.Max(1, powerLevel);
            foodProgress = Math.Max(0, foodProgress);
            startScore = Math.Max(0, startScore);
            startMissiles = Math.Max(0, startMissiles);
            startPower = Math.Max(1, startPower);
            startFood = Math.Max(0, startFood);
        }
    }
}