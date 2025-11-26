using UnityEngine;
using UnityEngine.UI;
using MG_HexGameTBS.PlaybleObjects;
using Sirenix.OdinInspector;
using System.Collections.Generic;
using MG_HexGameTBS.Unit;
using System.Linq;

namespace MG_HexGameTBS.UI
{
    public class MGUI_UnitPanel_DetailedView : MonoBehaviour
    {
        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private GameObject _cardPrefab;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Transform _cardContainer;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Button _buttonNext;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Button _buttonBack;
        #endregion Поля: Required

        #region Поля
        [BoxGroup("SETTINGS"), SerializeField, Tooltip("Сколько карточек юнитов отображать на одной странице.")] private int _cardsPerPage = 4;
        [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
        #endregion Поля

        private MG_HexDivision _currentDivision;
        private List<MG_Unit> _allUnits;
        private int _currentPage = 0;
        private int _totalPages = 0;

        #region Методы UNITY
        private void Awake()
        {
            if (_cardPrefab == null) DebugUtils.LogMissingReference(this, nameof(_cardPrefab));
            if (_cardContainer == null) DebugUtils.LogMissingReference(this, nameof(_cardContainer));
            if (_buttonBack == null) DebugUtils.LogMissingReference(this, nameof(_buttonBack));
            if (_buttonBack == null) DebugUtils.LogMissingReference(this, nameof(_buttonBack));

            _buttonNext.onClick.AddListener(NextPage);
            _buttonBack.onClick.AddListener(BackPage);
        }
        #endregion Методы UNITY

        #region Публичные методы
        public void DisplayDivision(MG_HexDivision division)
        {
            if (division == null) return;

            _currentDivision = division;
            _allUnits = _currentDivision.UnitFormation.GetAllUnits();

            // Сбрасываем пагинацию и обновляем отображение
            _currentPage = 0;
            CalculatePages();
            RefreshDisplay();
        }
        #endregion Публичные методы

        #region Личные методы
        private void CalculatePages()
        {
            if (_allUnits == null || !_allUnits.Any() || _cardsPerPage <= 0)
            {
                _totalPages = 0;
            }
            else
            {
                _totalPages = Mathf.CeilToInt((float)_allUnits.Count / _cardsPerPage);
            }
        }

        private void RefreshDisplay()
        {
            ClearGrid();

            int totalSlotsToDisplay = _cardsPerPage;
            int totalUnits = _allUnits?.Count ?? 0;

            // Если юнитов нет, все равно отображаем пустые карточки
            if (totalUnits == 0)
            {
                for (int i = 0; i < totalSlotsToDisplay; i++)
                {
                    Instantiate(_cardPrefab, _cardContainer);
                }
                UpdateButtons();
                return;
            }

            int startIndex = _currentPage * _cardsPerPage;

            for (int i = 0; i < totalSlotsToDisplay; i++)
            {
                GameObject cardGO = Instantiate(_cardPrefab, _cardContainer);
                int unitIndex = startIndex + i;

                if (unitIndex < totalUnits)
                {
                    MGUI_UnitPanel_DetailedCard cardUI = cardGO.GetComponent<MGUI_UnitPanel_DetailedCard>();
                    if (cardUI != null)
                    {
                        cardUI.Setup(_allUnits[unitIndex]);
                    }
                }
                // Если юнита нет, ничего не делаем. Префаб останется в исходном (пустом) состоянии.
            }

            ColoredDebug.CLog(gameObject, "<color=cyan>DetailedView:</color> Обновление страницы. Текущая: <color=yellow>{0}/{1}</color>.", _ColoredDebug, _currentPage + 1, _totalPages);
            UpdateButtons();
        }

        private void NextPage()
        {
            if (_currentPage < _totalPages - 1)
            {
                _currentPage++;
                RefreshDisplay();
            }
        }

        private void BackPage()
        {
            if (_currentPage > 0)
            {
                _currentPage--;
                RefreshDisplay();
            }
        }

        private void UpdateButtons()
        {
            _buttonBack.interactable = _currentPage > 0;
            _buttonNext.interactable = _currentPage < _totalPages - 1;
        }

        private void ClearGrid()
        {
            for (int i = _cardContainer.childCount - 1; i >= 0; i--)
            {
                Destroy(_cardContainer.GetChild(i).gameObject);
            }
        }
        #endregion Личные методы
    }
}