using UnityEngine;

namespace HowOldIsTheForest.Health
{
    public class ForestHealth : MonoBehaviour
    {
        [Header("Health Metrics")]
        [Range(0f, 1f)] public float treeDensity = 1f;
        [Range(0f, 1f)] public float speciesDiversity = 1f;
        [Range(0f, 1f)] public float ageStructure = 1f;
        [Range(0f, 1f)] public float soilQuality = 1f;
        [Range(0f, 1f)] public float waterSupply = 1f;

        [Header("Weights")]
        public float densityWeight = 0.3f;
        public float diversityWeight = 0.25f;
        public float ageWeight = 0.25f;
        public float soilWeight = 0.1f;
        public float waterWeight = 0.1f;

        public float OverallHealth { get; private set; }

        void Start()
        {
            CalculateHealth();
        }

        public void CalculateHealth()
        {
            OverallHealth = (
                treeDensity * densityWeight +
                speciesDiversity * diversityWeight +
                ageStructure * ageWeight +
                soilQuality * soilWeight +
                waterSupply * waterWeight
            ) * 100f;
        }

        public void OnTreeCut()
        {
            treeDensity = Mathf.Max(0f, treeDensity - 0.001f);
            ageStructure = Mathf.Max(0f, ageStructure - 0.0005f);
            CalculateHealth();
        }

        public void OnTreePlanted()
        {
            treeDensity = Mathf.Min(1f, treeDensity + 0.002f);
            speciesDiversity = Mathf.Min(1f, speciesDiversity + 0.001f);
            CalculateHealth();
        }

        public string GetHealthStatus()
        {
            if (OverallHealth >= 90f) return "Ausgezeichnet";
            if (OverallHealth >= 70f) return "Gesund";
            if (OverallHealth >= 50f) return "Stabil";
            if (OverallHealth >= 25f) return "Gefährdet";
            return "Kritisch";
        }
    }
}
