using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor; // Необходимо для работы с ассетами в редакторе
#endif

namespace MG_HexGameTBS.Building
{
    public enum BuildingCategory
    {
        NotSet,
        Military,
        Industrial,
        Social,
        Science,
        Culture,
        ConstructionYard,
        Agriculture,
        Hydrology,
        Manpower,
        Political,
        Other,
        MilitaryFactory,
    }

    [CreateAssetMenu(fileName = "buildingType_", menuName = "--->MG_Hex/MG_BuildingTypeSO ", order = 51)]
    public class MG_BuildingTypeSO : ScriptableObject
    {
        #region Поля
        [BoxGroup("Properties"), Required(InfoMessageType.Error), SerializeField] private string _id;
        [BoxGroup("Properties"), Required(InfoMessageType.Error), SerializeField] private string _buildingName;
        [BoxGroup("Properties"), Required(InfoMessageType.Error), SerializeField] private Sprite _icon;
        [BoxGroup("Properties"), Required(InfoMessageType.Error), SerializeField] private Sprite _buildingSprite;
        ///[BoxGroup("Properties"), Required(InfoMessageType.Error), SerializeField] private GameObject _buildingPrefab;
        //[BoxGroup("Properties"), Required(InfoMessageType.Error), SerializeField] private int _productionTime;
        [BoxGroup("Properties"), Required(InfoMessageType.Error), SerializeField] private List<ResourceCostTurns> _buildCost;
        [BoxGroup("Properties"), Required(InfoMessageType.Error), SerializeField] private List<ResourceCostTurns> _maintenanceCost;
        [BoxGroup("Properties"), Required(InfoMessageType.Error), SerializeField] private List<ResourceCostTurns> _income;
        [BoxGroup("Properties"), Required(InfoMessageType.Error), SerializeField] private BuildingCategory _category;
        [BoxGroup("Properties"), Required(InfoMessageType.Error), SerializeField] private string _description = "Essential infrastructure for your faction.";
        [BoxGroup("Properties"), Required(InfoMessageType.Error), SerializeField] private int _growBorders;

        public string Id { get => _id; }
        public Sprite BuildingSprite { get => _buildingSprite; }
        public IReadOnlyList<ResourceCostTurns> MaintenanceCost { get => _maintenanceCost;  }
        public IReadOnlyList<ResourceCostTurns> Income { get => _income;  }
        public string BuildingName { get => _buildingName;  }
        public Sprite Icon { get => _icon;  }
        //public int ProductionTime { get => _productionTime; }
        public IReadOnlyList<ResourceCostTurns> BuildCost { get => _buildCost; }
        public BuildingCategory Category { get => _category; }
        public string Description { get => _description;  }
        public int GrowBorders { get => _growBorders;}

        ///public GameObject BuildingPrefab { get => _buildingPrefab; }
        #endregion Поля

        public int GetTimeCost()
        {
            foreach (var cost in _buildCost)
            {
                if (cost.IsTime())
                {
                    return cost.Amount;
                }
            }
            return 0;
        }

        public bool IsConstructionYard()
        {
            return Category == BuildingCategory.ConstructionYard;
        }
        
        public bool IsMilitaryFactory()
        {
            return Category == BuildingCategory.MilitaryFactory;
        }

#if UNITY_EDITOR
        [Button(ButtonSizes.Medium, Name = "Найти и установить спрайт по имени файла")]
        private void FindAndSetSprite()
        {
            // 1. Получаем имя файла этого ScriptableObject (без расширения .asset)
            string assetName = this.name;

            // 2. Формируем строку для поиска: ищем ассеты с таким именем и типом "Sprite"
            string searchFilter = $"{assetName} t:Sprite";
            string[] guids = AssetDatabase.FindAssets(searchFilter);

            // 3. Проверяем результат поиска
            if (guids.Length == 0)
            {
                Debug.LogWarning($"Спрайт с именем '{assetName}' не найден в проекте.", this);
                return;
            }

            if (guids.Length > 1)
            {
                Debug.LogWarning($"Найдено несколько спрайтов с именем '{assetName}'. Будет использован первый найденный.", this);
            }

            // 4. Получаем путь к первому найденному ассету
            string path = AssetDatabase.GUIDToAssetPath(guids[0]);

            // 5. Загружаем ассет (спрайт) по этому пути
            Sprite foundSprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);

            // 6. Назначаем найденный спрайт и помечаем объект как "измененный"
            if (foundSprite != null)
            {
                _buildingSprite = foundSprite;
                EditorUtility.SetDirty(this); // Сообщаем Unity, что ассет был изменен
                Debug.Log($"Спрайт '{foundSprite.name}' успешно назначен для '{this.name}'.", this);
            }
            else
            {
                Debug.LogError($"Не удалось загрузить спрайт по пути: {path}", this);
            }
        }
#endif
    }
}