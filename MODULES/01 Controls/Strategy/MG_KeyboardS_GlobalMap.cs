//////////////////////////////////////////////////////////////////////////
//
//	MG_MouseS_GlobalMapControl.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Основная стратегия управления клавиатурой на глобальной карте 				
//			    
/////////////////////////////////////////////////////////////////////////////////

using MG_Base.Control;
using MG_HexGameTBS.RestrictionCameraArea;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MG_HexGameTBS.Control.Strategy
{
    public class MG_KeyboardS_GlobalMap : MG_KeyboardStrategy
    {
        #region Поля
        [BoxGroup("Настройки камеры"), SerializeField] private float _speedCamMovement = 20.0f;
        [BoxGroup("Настройки камеры"), SerializeField] private float _zoomMin = 5f;
        [BoxGroup("Настройки камеры"), SerializeField] private float _zoomMax = 25f;
        [BoxGroup("Настройки камеры"), SerializeField] private float _defaultZoom = 10f;
        private float _x = 0f;
        private float _y = 0f;
        private float _z = -10f;
        private Camera _mainCamera;
        private GameObject _mainCameraGameObject;
        #endregion Поля

        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-1), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_RestrictionCameraArea _restrictionCameraArea;
        #endregion Поля: Необходимые модули/компоненты

        #region Методы UNITY
        private void Awake()
        {
            _mainCamera = Camera.main;
            _mainCameraGameObject = _mainCamera.gameObject;

            if (_mainCamera == null) Debug.Log("<color=red>MG_KeyboardS_GlobalMap Awake(): объект 'Camera.main' НЕ НАЙДЕН!</color>");            
            if (_mainCameraGameObject == null) Debug.Log("<color=red>MG_KeyboardS_GlobalMap Awake(): объект '_mainCameraGameObject' не прикреплен!</color>");
            if (_restrictionCameraArea == null) Debug.Log("<color=red>MG_KeyboardS_GlobalMap Awake(): объект для _restrictionCameraArea не прикреплен!</color>");

        }
        #endregion Методы UNITY

        #region Родительские перегружаемые методы MG_KeyboardStrategy

        public override void AnyAfter()
        {
        }

        public override void AnyPressed()
        {
            CameraMovement();
            _restrictionCameraArea.CheckAndRestrictCamera();
            CameraZoom();
        }

        public override void Idling()
        {
        }
        #endregion #region Родительские методы MG_KeyboardStrategy

        #region Личные методы

        private void CameraMovement()
        {
            _x = _mainCameraGameObject.transform.position.x;
            _y = _mainCameraGameObject.transform.position.y;
            _z = _mainCameraGameObject.transform.position.z;
            if (Input.GetKey(KeyCode.D))
            {
                float bonusSpeed = 0;
                if (Input.GetKey(KeyCode.LeftShift))
                {
                    bonusSpeed = _speedCamMovement * 2;
                }
                _x = _x + ((_speedCamMovement + bonusSpeed) * Time.deltaTime);
                _mainCameraGameObject.transform.position = new Vector3(_x, _y, _z);
            }
            if (Input.GetKey(KeyCode.A))
            {
                float bonusSpeed = 0;
                if (Input.GetKey(KeyCode.LeftShift))
                {
                    bonusSpeed = _speedCamMovement * 2;
                }
                _x = _x - ((_speedCamMovement + bonusSpeed) * Time.deltaTime);
                _mainCameraGameObject.transform.position = new Vector3(_x, _y, _z);
            }
            if (Input.GetKey(KeyCode.S))
            {
                float bonusSpeed = 0;
                if (Input.GetKey(KeyCode.LeftShift))
                {
                    bonusSpeed = _speedCamMovement * 2;
                }
                _y = _y - ((_speedCamMovement + bonusSpeed) * Time.deltaTime);
                _mainCameraGameObject.transform.position = new Vector3(_x, _y, _z);
            }
            if (Input.GetKey(KeyCode.W))
            {
                float bonusSpeed = 0;
                if (Input.GetKey(KeyCode.LeftShift))
                {
                    bonusSpeed = _speedCamMovement * 2;
                }
                _y = _y + ((_speedCamMovement + bonusSpeed) * Time.deltaTime);
                _mainCameraGameObject.transform.position = new Vector3(_x, _y, _z);
            }
        }

        private void CameraZoom()
        {
            if (Input.GetKey(KeyCode.KeypadPlus))
            {
                _mainCamera.orthographicSize = _zoomMin;
            }

            if (Input.GetKey(KeyCode.KeypadMinus))
            {
                _mainCamera.orthographicSize = _zoomMax;
            }

            if (Input.GetKey(KeyCode.Keypad5))
            {
                _mainCamera.orthographicSize = _defaultZoom;
            }
        }
        #endregion Личные методы
    }
}
