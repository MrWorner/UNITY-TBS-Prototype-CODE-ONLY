using UnityEngine;
using UnityEngine.UI;
using MG_HexGameTBS.Unit;
using Sirenix.OdinInspector;
using TMPro;

namespace MG_HexGameTBS.UI
{
    public class MGUI_UnitPanel_DetailedCard : MonoBehaviour
    {
        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _background;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _unitSprite;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Image _unitIcon;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Slider _healthBar;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Slider _experienceBar;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private GameObject _EmptyPanel;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _unitName;
        #endregion Поля: Required

        #region Публичные методы
        public void Setup(MG_Unit unit)
        {
            if (unit == null)
            {
                return;
            }

            _EmptyPanel.SetActive(false);

            MG_UnitTypeSO unitType = unit.UnitType;
            _unitSprite.sprite = unitType.UnitSprite;
            _unitIcon.sprite = unitType.Icon;

            _unitName.text = unitType.UnitName;

            // ПРИМЕЧАНИЕ: Логика получения ТЕКУЩЕГО здоровья и опыта должна быть в классе MG_Unit.
            // Здесь для примера используется максимальное здоровье из UnitTypeSO и случайные значения.
            // Вам нужно будет заменить это на реальные данные из вашего класса MG_Unit.
            _healthBar.value = Random.Range(0.3f, 1.0f); // Пример: (float)unit.CurrentHealth / unitType.Health;
            _experienceBar.value = Random.Range(0.1f, 0.8f); // Пример: (float)unit.CurrentExperience / unit.ExperienceForNextRank;
        }
        #endregion Публичные методы
    }
}