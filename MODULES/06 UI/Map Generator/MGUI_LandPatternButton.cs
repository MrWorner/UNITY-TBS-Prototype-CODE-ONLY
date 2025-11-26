using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityRandom = UnityEngine.Random;

namespace NW_GlobalMap.MG_HexGameTBS.MapGenerator
{
    public class MGUI_LandPatternButton : MonoBehaviour
    {
        [BoxGroup("Позиция для паттерна"), Required(InfoMessageType.Error), SerializeField] private Vector2Int _id;
        [BoxGroup("ID объекта должен быть уникальным"), Required(InfoMessageType.Error), SerializeField] private bool _isLand = false;
        private Button _button;

        public Vector2Int Id { get => _id; }
        public bool IsLand { get => _isLand; }

        private void Awake()
        {
            _button = GetComponent<Button>();
            _button.onClick.AddListener(() => ChangeState());
        }

        private void Start()
        {
            ChangeColor();
        }

        public void SetId(int x, int y)
        {
            _id = new Vector2Int(x, y);
        }

        private void ChangeState()
        {
            _isLand = !_isLand;
            ChangeColor();
        }

        private void ChangeColor()
        {
            if (_isLand)
            {
                GetComponent<Image>().color = Color.green;
            }
            else
            {
                GetComponent<Image>().color = Color.blue;
            }
        }
    }
}