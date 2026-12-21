using UnityEngine;

namespace HowOldIsTheForest.Trees
{
    public class TreeData : MonoBehaviour
    {
        [Header("References")]
        public TreeSpecies species;

        [Header("Current State")]
        public int currentAge = 1;
        public float currentHeight = 0.5f;
        public float currentDiameter = 2f; // cm
        public float health = 1f; // 0-1

        [Header("Flags")]
        public bool isCut = false;
        public bool isAnalyzed = false;
        public bool hasFossils = false;

        private float growthTimer = 0f;
        private const float SECONDS_PER_YEAR = 60f; // 1 real minute = 1 tree year

        void Update()
        {
            if (!isCut && health > 0)
            {
                growthTimer += Time.deltaTime;
                if (growthTimer >= SECONDS_PER_YEAR)
                {
                    GrowOneYear();
                    growthTimer = 0f;
                }
            }
        }

        public void GrowOneYear()
        {
            if (currentAge >= species.maxAge) return;

            currentAge++;
            float growth = species.growthRate * species.growthCurve.Evaluate((float)currentAge / species.maxAge);
            currentDiameter += growth;
            currentHeight = Mathf.Min(currentHeight + (growth * 0.1f), species.maxHeight);
        }

        public int GetAnnualRings()
        {
            return currentAge;
        }

        public float GetWoodVolume()
        {
            // Volume approximation: cylinder
            float radius = currentDiameter / 200f; // cm to m, divided by 2
            float volume = Mathf.PI * radius * radius * currentHeight;
            return volume;
        }

        public float GetWoodValue()
        {
            return GetWoodVolume() * species.baseWoodValue * health;
        }

        public void Cut()
        {
            isCut = true;
            // Trigger falling animation, then destroy or convert to log
        }

        public void AnalyzeRings(int playerCount, int actualRings)
        {
            isAnalyzed = true;
            float accuracy = 1f - Mathf.Abs(playerCount - actualRings) / (float)actualRings;
            // Reward knowledge points based on accuracy
        }
    }
}
