using UnityEngine;
using System.Collections.Generic;

namespace MG_HexGameTBS.Science
{
    public class ScienceManager : MonoBehaviour
    {
        public float currentMilitaryScience;
        public float currentEngineeringScience;
        public float currentSocialScience;

        private ResearchProject activeResearch;

        public void StartResearch(TechnologySO tech)
        {
            if (activeResearch != null)
            {
                Debug.LogWarning("Уже исследуется технология! Сначала завершите или отмените её.");
                return;
            }
            activeResearch = new ResearchProject(tech);
            Debug.Log($"Начато исследование: {tech.techName}");
        }

        public void CancelResearch()
        {
            if (activeResearch != null)
            {
                Debug.Log($"Отменено исследование: {activeResearch.technology.techName}");
                activeResearch = null;
            }
        }

        public void TickResearch()
        {
            if (activeResearch == null) return;

            float militaryProgress = activeResearch.technology.requiredMilitary > 0
                ? Mathf.Min(currentMilitaryScience, activeResearch.technology.requiredMilitary) / activeResearch.technology.requiredMilitary
                : 1f;

            float engineeringProgress = activeResearch.technology.requiredEngineering > 0
                ? Mathf.Min(currentEngineeringScience, activeResearch.technology.requiredEngineering) / activeResearch.technology.requiredEngineering
                : 1f;

            float socialProgress = activeResearch.technology.requiredSocial > 0
                ? Mathf.Min(currentSocialScience, activeResearch.technology.requiredSocial) / activeResearch.technology.requiredSocial
                : 1f;

            // Среднее по всем типам науки
            float combinedProgress = (militaryProgress + engineeringProgress + socialProgress) / 3f;

            activeResearch.currentProgress += combinedProgress;

            if (activeResearch.currentProgress >= activeResearch.technology.researchTime)
            {
                CompleteResearch();
            }
        }

        private void CompleteResearch()
        {
            activeResearch.isCompleted = true;
            Debug.Log($"Исследование завершено: {activeResearch.technology.techName}");
            // Здесь можно вызвать события открытия зданий/юнитов
            activeResearch = null;
        }
    }
}
