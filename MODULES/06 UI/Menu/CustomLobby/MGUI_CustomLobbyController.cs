using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityRandom = UnityEngine.Random;

namespace Experimental
{
    public class MGUI_CustomLobbyController : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_CustomLobbyView _view;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля

        #endregion Поля

        private void Awake()
        {
            if (_view == null) Debug.Log("<color=red>MGUI_CustomLobbyController Awake(): '_view' не задан!</color>", this);
        }

        public void AddNewPlayer()
        {

        }

        public void RemovePlayer()
        {

        }

        public void ChangePlayer()
        {

        }


        public void StartTheGame()
        {

        }

        public void ShowMapSelector()
        {

        }

        public void HideMapSelector()
        {

        }
    }
}