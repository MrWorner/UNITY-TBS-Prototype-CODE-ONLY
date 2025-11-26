/////////////////////////////////////////////////////////////////////////////////
//
//	MG_MiniMapRenderSettings.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//
//	Описание:	Настройки Рендера
//
/////////////////////////////////////////////////////////////////////////////////

using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MG_HexGameTBS.Minimap
{
    //[RequireComponent(typeof(Camera))]
    public class MG_MiniMapRenderSettings : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] Camera _minimapCamera;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля
        [BoxGroup("Настройки"), SerializeField] float _maxfps = 5f;
        #endregion Поля

        #region Методы UNITY
        void Start()
        {
            InvokeRepeating("Render", 0f, 1f / _maxfps);
        }
        void OnPostRender()
        {
            _minimapCamera.enabled = false;
        }
        #endregion Методы UNITY

        #region Личные методы
        void Render()
        {
            _minimapCamera.enabled = true;
        }
        #endregion Личные методы
    }
}
