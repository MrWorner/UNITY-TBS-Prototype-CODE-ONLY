using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MG_HexGameTBS.UI.ScenarioEditor
{
    public class MGWN_ResourceTypeSelectorView : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private RecyclingListView _scrollView;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private GameObject _canvas;
        #endregion Поля: Необходимые модули/компоненты

        #region Методы UNITY
        private void Awake()
        {
            if (_scrollView == null) Debug.Log("<color=red>MGWN_ResourceTypeSelectorView Awake(): '_scrollView' не задан!</color>", this);
            if (_canvas == null) Debug.Log("<color=red>MGWN_ResourceTypeSelectorView Awake(): '_canvas_Window' не задан!</color>", this);
        }
        #endregion Методы UNITY

        #region Свойства
        public RecyclingListView ScrollView { get => _scrollView; }
        #endregion Свойства

        #region Публичные методы
        public void Show()
        {
            _canvas.SetActive(true);
            ClearScrollView();
        }

        public void Hide()
        {
            _canvas.SetActive(false);
        }

        private void ClearScrollView()
        {
            _scrollView.Clear();
        }
        #endregion Публичные методы
    }
}
