using UnityEngine;

namespace HowOldIsTheForest.Tools
{
    public enum ToolType
    {
        NailScissors,
        HandSaw,
        Axe,
        Chainsaw,
        Harvester,
        AncientDevice
    }

    [CreateAssetMenu(fileName = "NewTool", menuName = "Forest/Tool")]
    public class ToolData : ScriptableObject
    {
        public ToolType toolType;
        public string toolName;
        [TextArea(2, 3)]
        public string description;

        [Header("Cutting")]
        public int maxTreeAge = 3;
        public float cuttingSpeed = 1f;
        public float efficiency = 1f; // 0-1, affects wood yield

        [Header("Unlock")]
        public int requiredKnowledgePoints = 0;
        public float requiredMoney = 0f;

        [Header("Visual")]
        public GameObject worldModel;
        public Sprite icon;
    }

    public class ToolBase : MonoBehaviour
    {
        public ToolData toolData;
        protected bool isUsing = false;

        public virtual void Use()
        {
            isUsing = true;
        }

        public virtual void StopUse()
        {
            isUsing = false;
        }

        public virtual bool CanCutTree(int treeAge)
        {
            return treeAge <= toolData.maxTreeAge;
        }
    }
}
