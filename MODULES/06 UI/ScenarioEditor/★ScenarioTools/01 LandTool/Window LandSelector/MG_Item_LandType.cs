using MG_HexGameTBS.Map;
using MG_HexGameTBS.UI.ScenarioEditor;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MG_HexGameTBS.UI
{
    public class MG_Item_LandType : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {

        private static MG_Item_LandType _currentChosen;

        #region Поля: Необходимые модули/компоненты
        //[PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _btn_BrushSize_Replace;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля
        [BoxGroup("Settings"), SerializeField] private Image _icon_firstLayer;
        [BoxGroup("Settings"), SerializeField] private Image _icon_secondLayer;
        [BoxGroup("Settings"), SerializeField] private Image _background;
        [BoxGroup("Settings"), SerializeField] private TextMeshProUGUI _text;
        [BoxGroup("Settings"), SerializeField] private Button _button;
        [BoxGroup("Settings"), SerializeField] private MG_HexCellType _type;

        public MG_HexCellType Type { get => _type;  }
        #endregion Поля

        #region Свойства
        #endregion Свойства

        #region Методы UNITY
        private void Awake()
        {
            if (_icon_firstLayer == null) Debug.Log("<color=red>MG_Item_LandType Awake(): '_icon_firstLayer' не задан!</color>", this);
            if (_icon_secondLayer == null) Debug.Log("<color=red>MG_Item_LandType Awake(): '_icon_secondLayer' не задан!</color>", this);
            if (_background == null) Debug.Log("<color=red>MG_Item_LandType Awake(): '_background' не задан!</color>", this);
            if (_text == null) Debug.Log("<color=red>MG_Item_LandType Awake(): '_text' не задан!</color>", this);
            if (_button == null) Debug.Log("<color=red>MG_Item_LandType Awake(): '_button' не задан!</color>", this);

            _button.onClick.AddListener(() => OnPress());

            //SetUnchosed();
        }
        #endregion Методы UNITY

        #region Публичные методы
        public void SetInfo(MG_HexCellType type)
        {
            _type = type;

            if (type == null)
            {
                _text.text = "";
                _icon_firstLayer.sprite = null;

                gameObject.SetActive(false);

                //Debug.Log("SetInfo null");
                return;
            }

            gameObject.SetActive(true);

            _text.text = type.Name;

            if (type.GroundVariants.Any())
            {
                _icon_firstLayer.sprite = type.GroundVariants[0].sprite;
            }
            else
            {
                Debug.Log("<color=red>MG_Item_LandType SetInfo(): 'type.GroundVariants' не задан!</color>", this);
            }

            if (type.ObjectVariants.Any())
            {
                _icon_secondLayer.sprite = type.ObjectVariants[0].sprite;
            }
            else
            {
                Debug.Log("<color=red>MG_Item_LandType SetInfo(): 'type.GroundVariants' не задан!</color>", this);
            }

        }

        public void UpdateBackground(Color newColor)
        {
            _background.color = newColor;
        }


        public void OnPointerEnter(PointerEventData eventData)
        {
            /**
            if (!EventSystem.current.alreadySelecting)
            {
                EventSystem.current.SetSelectedGameObject(this.gameObject);                
            }
            **/

            if (_background.color != Color.green)
            {
                _background.color = Color.yellow;
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            ///EventSystem.current.SetSelectedGameObject(null);

            if (_background.color != Color.green)
            {
                _background.color = Color.white;
            }
        }


        public void OnDeselect(BaseEventData eventData)
        {
            this.GetComponent<Selectable>().OnPointerExit(null);
        }

        #endregion Публичные методы

        #region Личные методы
        private void OnPress()
        {
            //SetChosen();

            MGUI_LandSelectorController.Instance.UpdateChosenItemAndCloseWindow(_type);
        }

        //private void SetChosen()
        //{
        //    _background.color = Color.green;

        //    if (_currentChosen != null && _currentChosen != this)
        //    {
        //        _currentChosen.SetUnchosed();
        //    }

        //    _currentChosen = this;
        //}

        //private void SetUnchosed()
        //{
        //    _background.color = Color.black;
        //}    
        #endregion Личные методы
    }
}
