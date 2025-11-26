/////////////////////////////////////////////////////////////////////////////////
//
//	MG_UnderMouseCellStroke.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:   обводка клетки (наложение спрайта) под курсором у юнитов. 	    				
//
/////////////////////////////////////////////////////////////////////////////////

using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.PlaybleObjects;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MG_HexGameTBS.Map
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class MG_UnderMouseCellStroke : MonoBehaviour
    {
        //#region Поля: необходимые модули  
        //#endregion Поля: необходимые модули

        #region Поля      
        [PropertyOrder(0), BoxGroup("ДЕБАГ"), SerializeField, ReadOnly] private MG_HexDivision _chosenUnit;
        [PropertyOrder(0), BoxGroup("ДЕБАГ"), SerializeField, ReadOnly] private MG_HexDivision _otherUndermouseUnit;
        [PropertyOrder(0), BoxGroup("ДЕБАГ"), SerializeField, ReadOnly] private Vector2Int _cellPos;
        [PropertyOrder(0), BoxGroup("ДЕБАГ"), SerializeField, ReadOnly] private SpriteRenderer _sprite;
        [PropertyOrder(0), BoxGroup("ДЕБАГ"), SerializeField, ReadOnly] private bool _isVisible = false;
        [BoxGroup("Цвет для подкурсорной клетки"), SerializeField] Color _cellColor_InArea = Color.green;//в досягаемости зоны
        [BoxGroup("Цвет для подкурсорной клетки"), SerializeField] Color _cellColor_OutOfArea = Color.grey;//вне досягаемости зоны
        [BoxGroup("Цвет для подкурсорной клетки"), SerializeField] Color _cellColor_Unwalkable = Color.red;//непроходимый
        [BoxGroup("Цвет для подкурсорной клетки"), SerializeField] Color _cellColor_BlackFog = Color.black;//туман
        #endregion Поля

        #region Методы UNITY    
        private void Awake()
        {
            _sprite = GetComponent<SpriteRenderer>();
            if (_sprite == null) Debug.Log("<color=red>MG_UnderMouseCellStroke Awake(): не найден _sprite (SpriteRenderer)!</color>");
        }

        private void Start()
        {
            SetVisibe(false);
        }
        #endregion Методы UNITY

        #region Публичные методы
        public void SetPosition(Vector2Int cellPos, MG_HexDivision chosenUnit)
        {
            if (chosenUnit == null)
            {
                Debug.Log("<color=red>MG_UnderMouseCellStroke SetPosition: ОПАЧКИ! ОШИБОЧКА?!</color>", this);
                return;

            }

            _chosenUnit = chosenUnit;
            _cellPos = cellPos;
            transform.position = MG_GameManager.GlobalHexMap.CellPosToWorld(cellPos);

            CheckAndDeselectUnderMouseOtherUnit();

            if (cellPos == chosenUnit.Pos)
            {
                Hide();
                return;
            }
            else if (MG_GameManager.GlobalHexMap.IsCellOccupied(cellPos) && chosenUnit.Side.IsCellVisible(cellPos))
            {
                var units = MG_GameManager.GlobalHexMap.GetOccupyingUnits(cellPos);
                _otherUndermouseUnit = units.Last();
                _otherUndermouseUnit.Deselect();
                Hide();
                return;
            }

            if (_isVisible == false)
            {
                SetVisibe(true);
            }
            UpdateColor();
        }

        public void Hide()
        {
            if (_isVisible == true)
            {
                SetVisibe(false);
            }
        }

        public void UpdateColor()
        {
            var map = MG_GameManager.GlobalHexMap;
            var side = MG_GameManager.TurnManager.CurrentPlayer;

            //Курсор на клетки с черным туманом
            if (side.IsCellBlackFog(_cellPos))
            {
                _sprite.color = _cellColor_BlackFog;
                return;
            }

            //Курсор на клетки с непроходимым типом местности для выбранного юнита
            var unwalkableGroundTypes = _chosenUnit.Type.UnwalkableGroundTypes;
            Terrain groundType = MG_GameManager.GlobalHexMap.GetCellType(_cellPos).Terrain;

            bool isEmptyRoad = map.HasRoad(_cellPos) == false;
            if (unwalkableGroundTypes.Contains(groundType) && isEmptyRoad)
            {
                _sprite.color = _cellColor_Unwalkable;
                //Debug.Log("_cellColor_Unwalkable");
                return;
            }

            //Курсор на клетки в зоне досягаемости либо НЕ
            var area = _chosenUnit.Movement.GetPathContainer().PathInRange;
            if (area.Contains(_cellPos))
            {
                _sprite.color = _cellColor_InArea;
                //Debug.Log("_cellColor_InArea");
            }
            else
            {
                _sprite.color = _cellColor_OutOfArea;
                //Debug.Log("_cellColor_OutOfArea");
            }
        }
        #endregion Публичные методы

        #region Личные методы
        private void SetVisibe(bool visible)
        {
            if (visible)
            {
                if (_isVisible == visible)
                    return;

                _isVisible = true;
                if (!_sprite.enabled)
                {
                    _sprite.enabled = true;
                }
            }
            else
            {
                if (_isVisible == visible)
                    return;

                _isVisible = false;
                if (_sprite.enabled)
                {
                    _sprite.enabled = false;
                }
            }
        }

        private void CheckAndDeselectUnderMouseOtherUnit()
        {
            if (_otherUndermouseUnit != null)
            {
                if (_otherUndermouseUnit != _chosenUnit)
                {
                    _otherUndermouseUnit.Deselect();
                }
                _otherUndermouseUnit = null;
            }
        }
        #endregion Личные методы
    }
}
