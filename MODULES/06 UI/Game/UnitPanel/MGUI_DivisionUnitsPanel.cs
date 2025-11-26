using UnityEngine;
using UnityEngine.UI;
using MG_HexGameTBS.PlaybleObjects;
using Sirenix.OdinInspector;
using MG_HexGameTBS.Control.Strategy;

namespace MG_HexGameTBS.UI
{
    public class MGUI_DivisionUnitsPanel : MonoBehaviour
    {
        private static MGUI_DivisionUnitsPanel _instance;

        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private GameObject _canvas;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_MouseS_GlobalMapControl _globalMapControl;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Button _buttonToggle;

        [PropertyOrder(-1), BoxGroup("Required/Views"), Required(InfoMessageType.Error), SerializeField] private MGUI_UnitPanel_IconView _iconView;
        [PropertyOrder(-1), BoxGroup("Required/Views"), Required(InfoMessageType.Error), SerializeField] private MGUI_UnitPanel_DetailedView _detailedView;
        #endregion Поля: Required

        #region Поля
        [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _isDetailedViewActive = false;
        #endregion Поля

        #region Свойства
        public static MGUI_DivisionUnitsPanel Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindFirstObjectByType<MGUI_DivisionUnitsPanel>();
                }
                return _instance;
            }
        }
        #endregion Свойства

        #region Методы UNITY
        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                DebugUtils.LogInstanceAlreadyExists(this, _instance);
                Destroy(gameObject);
                return;
            }
            _instance = this;

            // --- Проверка ссылок ---
            if (_canvas == null) DebugUtils.LogMissingReference(this, nameof(_canvas));
            if (_globalMapControl == null) DebugUtils.LogMissingReference(this, nameof(_globalMapControl));
            if (_buttonToggle == null) DebugUtils.LogMissingReference(this, nameof(_buttonToggle));
            if (_iconView == null) DebugUtils.LogMissingReference(this, nameof(_iconView));
            if (_detailedView == null) DebugUtils.LogMissingReference(this, nameof(_detailedView));

            // --- Подписки на события ---
            _globalMapControl.OnDivisionSelected += ShowPanel;
            _globalMapControl.OnDivisionDeselected += (div) => HidePanel();
            _buttonToggle.onClick.AddListener(ToggleViewMode);
        }

        private void Start()
        {
            // --- Начальное состояние ---
            if (_canvas.activeSelf)
            {
                HidePanel();
            }
            // По умолчанию показываем режим иконок
            _isDetailedViewActive = false;
            UpdateActiveView();
        }
        #endregion Методы UNITY

        #region Личные методы
        private void ShowPanel(MG_HexDivision division)
        {
            if (division == null) return;
            ColoredDebug.CLog(gameObject, "<color=cyan>MGUI_DivisionUnitsPanel:</color> Показ панели для дивизии <color=yellow>{0}</color>.", _ColoredDebug, division.name);

            _canvas.SetActive(true);
            _buttonToggle.gameObject.SetActive(true);

            // Передаем данные в оба режима, чтобы при переключении они были готовы
            _iconView.DisplayDivision(division);
            _detailedView.DisplayDivision(division);
        }

        private void HidePanel()
        {
            if (!_canvas.activeSelf) return;
            ColoredDebug.CLog(gameObject, "<color=cyan>MGUI_DivisionUnitsPanel:</color> Панель скрыта.", _ColoredDebug);

            _canvas.SetActive(false);
            _buttonToggle.gameObject.SetActive(false);
        }

        private void ToggleViewMode()
        {
            _isDetailedViewActive = !_isDetailedViewActive;
            ColoredDebug.CLog(gameObject, "<color=lime>MGUI_DivisionUnitsPanel:</color> Переключение режима. Детальный вид: <color=yellow>{0}</color>.", _ColoredDebug, _isDetailedViewActive);
            UpdateActiveView();
        }

        private void UpdateActiveView()
        {
            // Включаем один режим и выключаем другой
            _iconView.gameObject.SetActive(!_isDetailedViewActive);
            _detailedView.gameObject.SetActive(_isDetailedViewActive);
        }
        #endregion Личные методы
    }
}