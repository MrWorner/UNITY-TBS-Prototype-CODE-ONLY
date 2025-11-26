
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
    public class MGUI_LandPatternController : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private List<MGUI_LandPatternButton> _landPatternButtons;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private GridLayoutGroup _gridLayoutGroup;
        #endregion Поля: Необходимые модули/компоненты

        private int _size = 2;

        private void Awake()
        {
            if (_landPatternButtons == null) Debug.Log("<color=red>MGUI_LandPatternController Awake(): '_landPatternButtons' не задан!</color>", this);
            if (_gridLayoutGroup == null) Debug.Log("<color=red>MGUI_LandPatternController Awake(): '_gridLayoutGroup' не задан!</color>", this);
     
        }

        private void Start()
        {
            UpdateButtonsVisibility();
            UpdateSize();
        }

        [Button]
        void FindAndGetAllButtons(int MaxSize = 5)
        {
            _landPatternButtons = new List<MGUI_LandPatternButton>(0);

            int x = 0;
            int y = 0;
            foreach (Transform cellTransform in transform)
            {
                string newName = string.Format("" + x + " " + y);
                cellTransform.gameObject.name = newName;
                var component = cellTransform.gameObject.GetComponent<MGUI_LandPatternButton>();
                if (component)
                {
                    component.SetId(x, y);
                    _landPatternButtons.Add(component);
                }

                x++;

                if (x >= MaxSize)
                {
                    y++;
                    x = 0;
                }
            }
        }

        public void Init(Slider slider_SizeOfLandPattern)
        {
            slider_SizeOfLandPattern.onValueChanged.AddListener(OnSliderMoved);
        }

        private void OnSliderMoved(float value)
        {
            int intValue = (int)value;
            _size = intValue;
            UpdateButtonsVisibility();
            UpdateSize();
        }

        private void UpdateButtonsVisibility()
        {
            foreach (var button in _landPatternButtons)
            {
                if (button.Id.x < _size && button.Id.y < _size)
                {
                    button.gameObject.SetActive(true);
                }
                else
                {
                    button.gameObject.SetActive(false);
                }
            }
        }

        private void UpdateSize()
        {
            int maxSize = 250;
            int currentSize = maxSize / _size;

            _gridLayoutGroup.cellSize = new Vector2(currentSize, currentSize);
        }

        public Color[,] GetColorMap()
        {
            Color[,] result = new Color[_size, _size];

            for (int x = 0; x < _size; x++)
            {
                for (int y = 0; y < _size; y++)
                {
                    foreach (var landPatternButton in _landPatternButtons)
                    {
                        if (landPatternButton.Id.x == x && landPatternButton.Id.y == y)
                        {
                            if (landPatternButton.IsLand)
                            {
                                result[x, y] = Color.green;
                            }
                            else
                            {
                                result[x, y] = Color.blue;
                            }
                            
                        }
                        
                    }
                }
            }

            return MirrorArray(result);
        }

        Color[,] MirrorArray(Color[,] original)
        {
            int width = original.GetLength(0);
            int height = original.GetLength(1);

            Color[,] mirrored = new Color[width, height];

            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    mirrored[i, j] = original[i, height - 1 - j];
                }
            }

            return mirrored;
        }
    }
}