using UnityEngine;
using System.Collections.Generic;

namespace MG_HexGameTBS.Science
{
    public enum ScienceField
    {
        Military,
        Engineering,
        Social
    }

    [CreateAssetMenu(fileName = "Tech_", menuName = "--->MG_Hex/Science/Technology", order = 60)]
    public class TechnologySO : ScriptableObject
    {
        [Header("Basic Info")]
        public string techId;                  // Уникальный ID
        public string techName;                // Название технологии
        [TextArea] public string description;  // Описание
        public Sprite icon;                    // Иконка для UI

        [Header("Requirements")]
        public List<TechnologySO> prerequisites; // Какие технологии нужно открыть перед этой
        public int requiredMilitary = 0;       // Сколько Military Science очков нужно
        public int requiredEngineering = 0;    // Сколько Engineering Science очков нужно
        public int requiredSocial = 0;         // Сколько Social Science очков нужно
        public int researchTime = 5;           // Ходы на изучение (при 100% прогрессе)

        [Header("Rewards")]
        public List<string> unlockBuildings;   // Какие здания откроются
        public List<string> unlockUnits;       // Какие юниты откроются
        public List<string> unlockPolicies;    // Какие указы/политики откроются
    }
}
