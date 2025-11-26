using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityRandom = UnityEngine.Random;


namespace MG_HexGameTBS.UI
{
    public class MGUI_BuyPanelMainView : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private GameObject _canvas;
        #endregion Поля: Необходимые модули/компоненты

        #region Методы UNITY
        private void Awake()
        {
            if (_canvas == null) Debug.Log("<color=red>MGUI_ResourceBarView Awake(): '_canvas' не задан!</color>", this);

        }
        #endregion Методы UNITY

        public void Show()
        {
            _canvas.SetActive(true);
        }


        public void Hide()
        {
            _canvas.SetActive(false);
        }
    }
}
