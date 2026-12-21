using UnityEngine;
using System.Collections.Generic;
using HowOldIsTheForest.Tools;

namespace HowOldIsTheForest.Player
{
    public class PlayerInventory : MonoBehaviour
    {
        [Header("Currencies")]
        public float money = 100f;
        public int knowledgePoints = 0;

        [Header("Resources")]
        public float wood = 0f;
        public float resin = 0f;
        public int fossils = 0;

        [Header("Tools")]
        public List<ToolData> unlockedTools = new List<ToolData>();
        public ToolData currentTool;

        public void AddMoney(float amount)
        {
            money += amount;
        }

        public bool SpendMoney(float amount)
        {
            if (money >= amount)
            {
                money -= amount;
                return true;
            }
            return false;
        }

        public void AddKnowledgePoints(int amount)
        {
            knowledgePoints += amount;
        }

        public bool SpendKnowledgePoints(int amount)
        {
            if (knowledgePoints >= amount)
            {
                knowledgePoints -= amount;
                return true;
            }
            return false;
        }

        public void AddWood(float amount)
        {
            wood += amount;
        }

        public void UnlockTool(ToolData tool)
        {
            if (!unlockedTools.Contains(tool))
            {
                if (SpendKnowledgePoints(tool.requiredKnowledgePoints) && SpendMoney(tool.requiredMoney))
                {
                    unlockedTools.Add(tool);
                }
            }
        }

        public void EquipTool(ToolData tool)
        {
            if (unlockedTools.Contains(tool))
            {
                currentTool = tool;
            }
        }
    }
}
