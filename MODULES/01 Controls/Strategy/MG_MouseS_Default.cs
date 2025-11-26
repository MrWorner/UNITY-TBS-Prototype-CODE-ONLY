using MG_Base.Control;
using MG_Base.UI;
using MG_HexGameTBS.Map;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MG_HexGameTBS.Control.Strategy
{
    public class MG_MouseS_Default : MG_MouseStrategy
    {
        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_DebugPanelController _debugPanelController;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля
        [BoxGroup("Debug"), SerializeField, ReadOnly] Vector3Int _clickedPos;

        private Camera _mainCamera;
        private GameObject _cameraObject;
        #endregion Поля

        #region Методы UNITY
        private void Awake()
        {
            _mainCamera = Camera.main;
            _cameraObject = _mainCamera.gameObject;
            ///_finalMap = _finalMap ?? MG_GameManager.GlobalHexMap;
            if (_debugPanelController == null) Debug.Log("<color=red>MG_MouseS_Default Awake(): объект '_debugPanelController' не прикреплен!</color>", this);
        }
        #endregion Методы UNITY

        #region Родительские перегружаемые методы MG_MouseStrategy
        public override void AnyBefore(Vector3 mousePos)
        {

        }

        public override void AnyAfter(Vector3 mousePos)
        {
            MG_CameraWheelZoomer_S.ZoomByMouseWeel(_mainCamera);
            var pos = _map.WorldToCellPos(mousePos);
            //var mousePosFixed = _finalMap.CellPosToWorld(pos);
            //_сursor.MoveCursorIso(mousePosFixed);
            SetDebugText(pos);
        }

        public override void Idling(Vector3 mousePos)
        {
            MG_CameraDragger.CheckAndDisableDrag();
        }

        public override void LeftClick(Vector3 mousePos)
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }
            MG_CameraDragger.Drag(_mainCamera, _cameraObject);//Перетаскивание с помощью зажатой мыши
        }

        public override void LeftClickDown(Vector3 mousePos)
        {

        }

        public override void RightClickDown(Vector3 mousePos)
        {

        }

        public override void MiddleClick(Vector3 mousePos)
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }
            MG_CameraDragger.Drag(_mainCamera, _cameraObject);//Перетаскивание с помощью зажатой мыши
        }

        public override void RightClick(Vector3 mousePos)
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }
            MG_CameraDragger.Drag(_mainCamera, _cameraObject);//Перетаскивание с помощью зажатой мыши
        }

        public override void OnStrategyDeactivated()
        {
            //throw new NotImplementedException();
        }

        public override void OnStrategyActivated()
        {
            //throw new NotImplementedException();
        }
        #endregion Родительские перегружаемые методы MG_MouseStrategy

        #region Личные методы
        private void SetDebugText(Vector2Int pos)
        {
            string text = "cellPos: x= " + pos.x + " y= " + pos.y;// + " mousePosFixed: x= " + mousePosFixed.x + " y= " + mousePosFixed.y;
            _debugPanelController.Show(text);
        }
        #endregion Личные методы
    }
}

