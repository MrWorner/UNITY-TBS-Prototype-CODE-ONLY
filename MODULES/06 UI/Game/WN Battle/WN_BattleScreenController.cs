//////////////////////////////////////////////////////////////////////////
//
//	WN_BattleScreen.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Окно битвы				
//			    
/////////////////////////////////////////////////////////////////////////////////

using MG_HexGameTBS.PlaybleObjects;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MG_HexGameTBS.UI
{
    [RequireComponent(typeof(WN_BattleScreenView))]
    public class WN_BattleScreenController : MonoBehaviour
    {

        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private WN_BattleScreenView _view;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля и Свойства
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MG_HexDivision _chosenUnit;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MG_HexDivision _chosenEnemy;
        #endregion Поля и Свойства

        private void Awake()
        {
            _view = _view ?? GetComponent<WN_BattleScreenView>();
            _view.WinButton.onClick.AddListener(WinChosen);
            _view.LoseButton.onClick.AddListener(LoseChosen);

            _view.SetVisible(false);
        }

        public void Show(MG_HexDivision unit, MG_HexDivision enemy)
        {
            SetData(unit, enemy);
            _view.SetVisible(true);
        }

        public void Hide()
        {
            _view.SetVisible(false);
        }

        private void SetData(MG_HexDivision unit, MG_HexDivision enemy)
        {
            _chosenUnit = unit;
            _chosenEnemy = enemy;
        }

        private void WinChosen()
        {
            Hide();
            ///_chosenEnemy.Remove();
        }

        private void LoseChosen()
        {
            Hide();
            ///_chosenUnit.Remove();
        }

    }
}
