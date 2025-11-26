using System.Collections.Generic;
using UnityEngine;

namespace MG_HexGameTBS.Science
{
    [CreateAssetMenu(fileName = "TechnologyLibrary", menuName = "--->MG_Hex/Science/Technology Library", order = 61)]
    public class TechnologyLibrary : ScriptableObject
    {
        [Header("Все доступные технологии")]
        public List<TechnologySO> technologies = new List<TechnologySO>();

        private Dictionary<string, TechnologySO> _techById;

        /// <summary>Подготавливает словарь для быстрого доступа.</summary>
        public void Initialize()
        {
            _techById = new Dictionary<string, TechnologySO>();

            foreach (var tech in technologies)
            {
                if (!_techById.ContainsKey(tech.techId))
                    _techById.Add(tech.techId, tech);
                else
                    Debug.LogWarning($"[TechnologyLibrary] Дублирующийся techId: {tech.techId}");
            }
        }

        /// <summary>Получить технологию по ID.</summary>
        public TechnologySO GetById(string techId)
        {
            if (_techById == null) Initialize();
            return _techById.TryGetValue(techId, out var tech) ? tech : null;
        }

        /// <summary>Получить все технологии определенного типа науки.</summary>
        public List<TechnologySO> GetByField(ScienceField field)
        {
            if (_techById == null) Initialize();
            return technologies.FindAll(t =>
                (field == ScienceField.Military && t.requiredMilitary > 0) ||
                (field == ScienceField.Engineering && t.requiredEngineering > 0) ||
                (field == ScienceField.Social && t.requiredSocial > 0));
        }

        /// <summary>Получить все доступные для исследования технологии (без невыполненных prereq).</summary>
        public List<TechnologySO> GetAvailable(List<TechnologySO> researched)
        {
            if (_techById == null) Initialize();
            List<TechnologySO> available = new List<TechnologySO>();

            foreach (var tech in technologies)
            {
                if (researched.Contains(tech)) continue;

                bool prerequisitesMet = true;
                foreach (var pre in tech.prerequisites)
                {
                    if (!researched.Contains(pre))
                    {
                        prerequisitesMet = false;
                        break;
                    }
                }

                if (prerequisitesMet)
                    available.Add(tech);
            }

            return available;
        }
    }
}
