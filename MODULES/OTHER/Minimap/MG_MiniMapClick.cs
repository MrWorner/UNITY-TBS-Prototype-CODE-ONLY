/////////////////////////////////////////////////////////////////////////////////
//
//	MG_MiniMapClick.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//
//	Описание:	Перемещение камеры по клику мини-карты.
//
/////////////////////////////////////////////////////////////////////////////////

using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.RestrictionCameraArea;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
//https://forum.unity.com/threads/interactable-minimap-using-raw-image-render-texture-solved.525486/

namespace MG_HexGameTBS.Minimap
{
    public class MG_MiniMapClick : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler
    {
        private static MG_MiniMapClick _instance;

        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] Camera _minimapCamera;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] Camera _mainCamera;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] RawImage _rawImage;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] MG_RestrictionCameraArea _restrictionCameraArea;
        #endregion Поля: Необходимые модули/компоненты

        private bool _isPointerDown = false;

        #region Методы UNITY
        void Awake()
        {
            if (_instance == null)
                _instance = this;
            else
                Debug.Log("<color=red>MG_MiniMapClick Awake(): найден лишний MG_MiniMapClick!</color>");

            if (_minimapCamera == null) Debug.Log("<color=red>MG_MiniMapClick Awake(): '_minimapCamera' не прикреплен!</color>");
            if (_mainCamera == null) Debug.Log("<color=red>MG_MiniMapClick Awake(): '_mainCamera' не прикреплен!</color>");
            if (_rawImage == null) Debug.Log("<color=red>MG_MiniMapClick Awake(): '_rawImage' не прикреплен!</color>");
            if (_restrictionCameraArea == null) Debug.Log("<color=red>MG_MiniMapClick Awake(): '_restrictionCameraArea' не прикреплен!</color>");
        }

        private void Update()
        {
            if (_isPointerDown)
            {
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_rawImage.rectTransform, Input.mousePosition, null, out Vector2 localCursorPoint))
                {
                    Rect imageRectSize = _rawImage.rectTransform.rect;
                    localCursorPoint.x = (localCursorPoint.x - imageRectSize.x) / imageRectSize.width;
                    localCursorPoint.y = (localCursorPoint.y - imageRectSize.y) / imageRectSize.height;
                    CheckAndSetCameraPosition(localCursorPoint);
                }
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _isPointerDown = true;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _isPointerDown = false;
        }

        public void OnPointerClick(PointerEventData eventData){}

        public void OnPointerEnter(PointerEventData eventData) { }
        #endregion Методы UNITY

        #region Личные методы
        private void CheckAndSetCameraPosition(Vector2 localCursor)
        {
            Vector3 position = _minimapCamera.ScreenToWorldPoint(new Vector2(localCursor.x * _minimapCamera.pixelWidth, localCursor.y * _minimapCamera.pixelHeight));

            if (MG_GameManager.GlobalHexMap.IsValidCell(position))
            {
                SetCameraPosition(position);
            }
            else
            {
                Vector2Int pos = (Vector2Int)MG_GameManager.GlobalHexMap.WorldToCellPos(position);

                Vector2Int min = new Vector2Int(0, 0);
                Vector2Int max = MG_GameManager.GlobalHexMap.Size;

                Vector2Int clampedValue = new Vector2Int(
                        Mathf.Clamp(pos.x, min.x, max.x),
                        Mathf.Clamp(pos.y, min.y, max.y));

                Vector3 worldPosFixed = MG_GameManager.GlobalHexMap.CellPosToWorld(clampedValue);
                SetCameraPosition(worldPosFixed);
                _restrictionCameraArea.CheckAndRestrictCamera();
            }
        }

        private void SetCameraPosition(Vector3 position)
        {
            _mainCamera.transform.position = new Vector3(position.x, position.y, -14);
        }

        #endregion Личные методы
    }
}