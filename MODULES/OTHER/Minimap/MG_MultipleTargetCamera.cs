/////////////////////////////////////////////////////////////////////////////////
//
//	MG_MultipleTargetCamera.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//
//	Описание:	Правильное расположение всей карты на мини-карте.
//
/////////////////////////////////////////////////////////////////////////////////

using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MG_HexGameTBS.Minimap
{
    public class MG_MultipleTargetCamera : MonoBehaviour
    {
        private static MG_MultipleTargetCamera _instance;

        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] Camera _minimapCamera;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля   
        [BoxGroup("Настройки"), SerializeField] Vector3 _offset = new Vector3(0, 0, -13);
        [BoxGroup("Настройки"), SerializeField] float _smoothTime = 0.001f;
        [BoxGroup("Настройки"), SerializeField] float _minZoom = 500f;
        [BoxGroup("Настройки"), SerializeField] float _maxZoom = 2.3f;
        [BoxGroup("Настройки"), SerializeField] float _zoomLimiter = 1000f;
        [BoxGroup("Debug"), SerializeField, ReadOnly] Vector3 velocity;
        [BoxGroup("Debug"), SerializeField, ReadOnly] List<Transform> targets;
        #endregion Поля

        #region Методы UNITY
        void Awake()
        {
            if (_instance == null)
                _instance = this;
            else
                Debug.Log("<color=red>MG_MultipleTargetCamera Awake(): найден лишний MG_MultipleTargetCamera!</color>");

            if (_minimapCamera == null) Debug.Log("<color=red>MG_MultipleTargetCamera Awake(): '_minimapCamera' не прикреплен!</color>");
        }
        #endregion Методы UNITY

        #region Публичные методы
        public void MoveAndZoomBounds()
        {
            //if (initializated)
            //{
            //    Debug.Log("<color=red>MG_MultipleTargetCamera Init(): УЖЕ ИНИЦИАЛИЗИРОВАНО!</color>");
            //    return;
            //}
            //initializated = true;

            if (targets.Count == 0)
            {
                return;
            }

            Move();
            Zoom();
            SetMaxOrthographicSize_Experimental();
        }

        public void AddWatcher(GameObject obj)
        {
            targets.Add(obj.transform);
        }
        #endregion Публичные методы

        #region Личные методы
        private void Zoom()
        {
            float newZoom = Mathf.Lerp(_maxZoom, _minZoom, GetGreatestDistance() / _zoomLimiter);
            //cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, newZoom, Time.deltaTime);
            _minimapCamera.orthographicSize = newZoom;
        }

        private float GetGreatestDistance()
        {
            var bounds = new Bounds(targets[0].position, Vector3.zero);
            for (int i = 0; i < targets.Count; i++)
            {
                bounds.Encapsulate(targets[i].position);
            }

            float result;
            var x = bounds.size.x;
            var y = bounds.size.y;

            if (x > y)
            {
                result = x;
            }
            else
            {
                result = y;
            }

            return result;
        }

        private void Move()
        {
            Vector3 centerPoint = GetPointCenter();

            Vector3 newPosition = centerPoint + _offset;

            //cam.transform.position = newPosition;
            _minimapCamera.transform.position = Vector3.SmoothDamp(_minimapCamera.transform.position, newPosition, ref velocity, _smoothTime);
        }

        private Vector3 GetPointCenter()
        {
            if (targets.Count == 1)
            {
                return targets[0].position;
            }

            var bounds = new Bounds(targets[0].position, Vector3.zero);
            for (int i = 0; i < targets.Count; i++)
            {
                bounds.Encapsulate(targets[i].position);
            }

            return bounds.center;
        }

        /// <summary>
        /// Неплохо работает на больших картах (300х300)
        /// </summary>
        private void SetMaxOrthographicSize_Experimental()
        {
            _minimapCamera.orthographicSize = 1;

            var highestX = 0f;
            var lowestX = 0f;
            var highestY = 0f;
            var lowestY = 0f;
            var zoomBuffer = 2f;


            foreach (var otherTransform in targets)
            {
                var hexPosition = otherTransform.position;

                if (hexPosition.x > highestX) highestX = hexPosition.x;
                if (hexPosition.x < lowestX) lowestX = hexPosition.x;
                if (hexPosition.y > highestY) highestY = hexPosition.y;
                if (hexPosition.y < lowestY) lowestY = hexPosition.y;
            }

            var highestXViewportPoint = _minimapCamera.WorldToViewportPoint(new Vector3(highestX + zoomBuffer, 0, 0)).x;
            var lowestXViewportPoint = _minimapCamera.WorldToViewportPoint(new Vector3(lowestX - zoomBuffer, 0, 0)).x;
            var highestYViewportPoint = _minimapCamera.WorldToViewportPoint(new Vector3(0, highestY + zoomBuffer, 0)).y;
            var lowestYViewportPoint = _minimapCamera.WorldToViewportPoint(new Vector3(0, lowestY - zoomBuffer, 0)).y;

            int i = 100000;

            while ((highestXViewportPoint > 1 || lowestXViewportPoint < 0 || highestYViewportPoint > 1 || lowestYViewportPoint < 0) && i > 0)
            {
                _minimapCamera.orthographicSize += 1;
                i--;

                 highestXViewportPoint = _minimapCamera.WorldToViewportPoint(new Vector3(highestX + zoomBuffer, 0, 0)).x;
                 lowestXViewportPoint = _minimapCamera.WorldToViewportPoint(new Vector3(lowestX - zoomBuffer, 0, 0)).x;
                 highestYViewportPoint = _minimapCamera.WorldToViewportPoint(new Vector3(0, highestY + zoomBuffer, 0)).y;
                 lowestYViewportPoint = _minimapCamera.WorldToViewportPoint(new Vector3(0, lowestY - zoomBuffer, 0)).y;
            }
        }
        #endregion Личные методы
    }
}
