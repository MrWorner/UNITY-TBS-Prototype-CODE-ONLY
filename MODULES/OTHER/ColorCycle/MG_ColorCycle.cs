//////////////////////////////////////////////////////////////////////////////
//
//	MG_ColorCycle.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание: Изменения цвета тайлмапа со временем
//
/////////////////////////////////////////////////////////////////////////////////

using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Map;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace MG_HexGameTBS.ColorCycle
{
    public class MG_ColorCycle : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] MG_GlobalHexMap _map;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), InfoBox("Не должен быть пустым!", InfoMessageType.Warning), SerializeField] Color[] _colors;        
        private int _currentIndex = 0;
        #endregion Поля: Необходимые модули/компоненты

        [BoxGroup("Настройки"), Required(InfoMessageType.Error), SerializeField] float _speed = 5;

        #region Методы UNITY
        private void Awake()
        {
            _map = _map ?? MG_GameManager.GlobalHexMap;
            if (_colors.Any() == false) Debug.Log("<color=red>MG_ColorCycle Awake(): '_colors' пустой!</color>", this);
        }

        private void Start()
        {
            _currentIndex = 0;
            SetColor(_colors[_currentIndex]);
        }
        #endregion

        #region Публичные методы
        public IEnumerator Cycle()
        {
            while (true)
            {
                var startColor = _map.GhostTileMap1.color;
                var endColor = _colors[0];
                if (_currentIndex + 1 < _colors.Length)
                {
                    endColor = _colors[_currentIndex + 1];
                }

                var newColor = Color.Lerp(startColor, endColor, Time.deltaTime * _speed);
                SetColor(newColor);

                if (newColor == endColor)
                {

                    if (_currentIndex + 1 < _colors.Length)
                    {
                        _currentIndex++;
                    }
                    else
                    {
                        _currentIndex = 0;
                    }
                }
                yield return 0;
            };
        }
        #endregion Публичные методы

        #region Личные методы
        private void SetColor(Color color)
        {
            _map.GhostTileMap1.color = color;
        }
        #endregion Личные методы
    }
}
