using MG_HexGameTBS.PlaybleObjects;
using MG_HexGameTBS.TurnControl;
using MG_HexGameTBS.UI.ScenarioEditor;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static MG_HexGameTBS.PlaybleObjects.MG_Faction;

namespace MG_HexGameTBS.UI
{
    public class MGUI_ResourceBarView : MonoBehaviour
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