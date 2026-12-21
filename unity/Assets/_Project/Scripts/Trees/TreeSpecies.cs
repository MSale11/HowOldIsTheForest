using UnityEngine;

namespace HowOldIsTheForest.Trees
{
    [CreateAssetMenu(fileName = "NewTreeSpecies", menuName = "Forest/Tree Species")]
    public class TreeSpecies : ScriptableObject
    {
        [Header("Basic Info")]
        public string speciesName;
        public string latinName;
        [TextArea(2, 4)]
        public string description;

        [Header("Growth")]
        public int minAge = 1;
        public int maxAge = 500;
        public float growthRate = 0.5f; // cm per year
        public float maxHeight = 30f; // meters
        public AnimationCurve growthCurve;

        [Header("Economy")]
        public float baseWoodValue = 100f; // per m³
        public float resinValue = 0f;

        [Header("Visual")]
        public GameObject treePrefab;
        public Color ringColor = new Color(0.8f, 0.6f, 0.4f);
        public Color leafColor = Color.green;

        [Header("Rarity")]
        [Range(0f, 1f)]
        public float spawnProbability = 0.5f;
        public bool isAncient = false;
    }
}
