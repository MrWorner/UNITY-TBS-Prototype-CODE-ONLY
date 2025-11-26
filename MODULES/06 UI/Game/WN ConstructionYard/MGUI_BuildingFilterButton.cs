#if UNITY_EDITOR
using UnityEditor;
#endif
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

namespace MG_HexGameTBS.UI.ConstructionYard
{
    public class MGUI_BuildingFilterButton : MonoBehaviour
    {
        public enum FilterType { Military, Resource }

        #region Поля: Обязательные ссылки
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField]
        private MGUI_BuildingPanel _panelController;

        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField]
        private Button _button;

        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField]
        private Image _backgroundImage;

        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField]
        private Image _iconImage;
        #endregion

        #region Поля: Настройки
        [BoxGroup("Settings"), SerializeField]
        private FilterType _filterType = FilterType.Resource;

        [BoxGroup("Settings"), ShowIf("_filterType", FilterType.Resource)]
        [OnValueChanged("OnResourceTypeChanged")]
        [SerializeField] private MG_ResourceTypeSO _resourceTypeScriptableObject;

        [BoxGroup("Settings"), SerializeField]
        private Color _activeColor = new Color(0.2f, 0.6f, 1f);

        [BoxGroup("Settings"), SerializeField]
        private Color _inactiveColor = Color.white;
        #endregion

        #region Поля: Отладка
        [BoxGroup("Debug"), SerializeField]
        protected bool _ColoredDebug;

        [BoxGroup("Debug"), SerializeField, ReadOnly]
        private object _filterId;

        [BoxGroup("Debug"), SerializeField, ReadOnly]
        private bool _isActive = false;
        #endregion

        #region Методы UNITY
        private void Awake()
        {
            if (_panelController == null) Debug.LogError($"Missing reference: {nameof(_panelController)} in {this.name}");
            if (_button == null) Debug.LogError($"Missing reference: {nameof(_button)} in {this.name}");
            if (_backgroundImage == null) Debug.LogError($"Missing reference: {nameof(_backgroundImage)} in {this.name}");
            if (_iconImage == null) Debug.LogError($"Missing reference: {nameof(_iconImage)} in {this.name}");

            if (_filterType == FilterType.Military)
            {
                _filterId = "Military";
            }
            else
            {
                _filterId = _resourceTypeScriptableObject;
                if (_resourceTypeScriptableObject == null)
                {
                    Debug.LogError($"Для кнопки '{name}' не назначен MG_ResourceTypeSO, хотя тип фильтра - Resource!", this);
                }
            }

            _button.onClick.AddListener(OnClick);
            ColoredDebug.CLog(gameObject, "<color=orange>MGUI_BuildingFilterButton:</color> Кнопка <color=yellow>{0}</color> инициализирована с фильтром <color=cyan>{1}</color>.", _ColoredDebug, this.name, _filterId?.ToString() ?? "NULL");
        }

        private void Start()
        {
            if (_panelController != null)
            {
                _panelController.OnFilterActivated += HandleFilterActivation;
            }
        }

        private void OnDestroy()
        {
            if (_panelController != null)
            {
                _panelController.OnFilterActivated -= HandleFilterActivation;
            }
        }
        #endregion

        #region Личные методы
        private void OnClick()
        {
            // --- ИЗМЕНЕНО: Кнопка больше не управляет своим состоянием _isActive напрямую. ---
            // Она просто сообщает панели, что на нее нажали.
            if (_filterId != null)
            {
                _panelController.FilterButtonClicked(_filterId);
            }
            ColoredDebug.CLog(gameObject, "<color=orange>MGUI_BuildingFilterButton:</color> Клик по кнопке <color=yellow>{0}</color>.", _ColoredDebug, this.name);
        }

        private void HandleFilterActivation(object activeFilterId)
        {
            // Состояние кнопки теперь полностью определяется тем, что пришло от панели.
            _isActive = (activeFilterId != null && activeFilterId.Equals(_filterId));
            UpdateVisuals();
        }

        private void UpdateVisuals()
        {
            if (_backgroundImage != null)
            {
                _backgroundImage.color = _isActive ? _activeColor : _inactiveColor;
            }
        }
        #endregion

        #region Инструменты для редактора (Odin Inspector)
#if UNITY_EDITOR
        private void OnValidate()
        {
        }

        private void OnResourceTypeChanged()
        {
            if (_filterType == FilterType.Resource && _resourceTypeScriptableObject != null)
            {
                SetIconFromScriptableObject();
                gameObject.name = "FilterBtn_" + _resourceTypeScriptableObject.name;
            }
        }

        [Button("Обновить иконку из ресурса (SO)"), BoxGroup("Editor Tools"), ShowIf("_filterType", FilterType.Resource)]
        private void SetIconFromScriptableObject()
        {
            if (_resourceTypeScriptableObject != null && _iconImage != null)
            {
                _iconImage.sprite = _resourceTypeScriptableObject.Icon;
                EditorUtility.SetDirty(_iconImage);
            }
            else
            {
                Debug.LogWarning("Невозможно установить иконку: _resourceTypeScriptableObject или _iconImage не назначены.", this);
            }
        }

        [Button("Создать кнопки для всех ресурсов", ButtonSizes.Large), BoxGroup("Editor Tools")]
        [InfoBox("Создаст копии этой кнопки для каждого уникального ресурса (MG_ResourceTypeSO) в проекте. Кнопка должна находиться внутри панели ( иметь родителя).")]
        private void CreateAllResourceFilterButtons()
        {
            if (transform.parent == null)
            {
                Debug.LogError("Эту кнопку нужно поместить на панель (задать родителя), чтобы создать дубликаты.", this);
                return;
            }

            string[] guids = AssetDatabase.FindAssets("t:MG_ResourceTypeSO");
            if (guids.Length == 0)
            {
                Debug.LogWarning("В проекте не найдено ни одного ассета типа MG_ResourceTypeSO.");
                return;
            }

            Undo.RecordObject(transform.parent.gameObject, "Create Resource Filter Buttons");

            GameObject prefab = PrefabUtility.GetCorrespondingObjectFromSource(this.gameObject);
            if (prefab == null)
            {
                Debug.LogError("Эта кнопка должна быть префабом для корректного создания копий.", this);
                return;
            }

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                MG_ResourceTypeSO resourceSO = AssetDatabase.LoadAssetAtPath<MG_ResourceTypeSO>(path);

                if (resourceSO != null)
                {
                    bool buttonExists = transform.parent.GetComponentsInChildren<MGUI_BuildingFilterButton>(true)
                                            .Any(btn => btn._resourceTypeScriptableObject == resourceSO);

                    if (buttonExists)
                    {
                        Debug.Log($"Кнопка для ресурса '{resourceSO.name}' уже существует. Пропускаем.");
                        continue;
                    }

                    GameObject newButtonGO = (GameObject)PrefabUtility.InstantiatePrefab(prefab, transform.parent);
                    newButtonGO.name = "FilterBtn_" + resourceSO.name;

                    MGUI_BuildingFilterButton newFilterButton = newButtonGO.GetComponent<MGUI_BuildingFilterButton>();
                    if (newFilterButton != null)
                    {
                        newFilterButton._filterType = FilterType.Resource;
                        newFilterButton._resourceTypeScriptableObject = resourceSO;
                        newFilterButton.OnResourceTypeChanged();
                    }
                }
            }
            Debug.Log($"Создано/проверено {guids.Length} кнопок-фильтров для всех найденных ресурсов.");
        }
#endif
        #endregion
    }
}

