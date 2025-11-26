using UnityEngine;

namespace MG_HexGameTBS.Science
{
    [System.Serializable]
    public class ResearchProject
    {
        public TechnologySO technology;
        public float currentProgress;
        public bool isCompleted;

        public ResearchProject(TechnologySO tech)
        {
            technology = tech;
            currentProgress = 0f;
            isCompleted = false;
        }

        public float GetProgressPercent()
        {
            if (technology == null) return 0f;
            return Mathf.Clamp01(currentProgress / technology.researchTime);
        }
    }
}
