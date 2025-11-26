using MG_HexGameTBS.Map;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MG_HexGameTBS.UI
{
    public class MG_RowItems_ResourceType : RecyclingListViewItem
    {

        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_Item_ResourceType Item_Column1;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_Item_ResourceType Item_Column2;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_Item_ResourceType Item_Column3;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_Item_ResourceType Item_Column4;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля
        #endregion Поля

        #region Свойства
        #endregion Свойства

        #region Методы UNITY
        private void Awake()
        {
            if (Item_Column1 == null) Debug.Log("<color=red>MG_RowItems_ResourceType Awake(): '_item_Column1' не задан!</color>", this);
            if (Item_Column2 == null) Debug.Log("<color=red>MG_RowItems_ResourceType Awake(): '_item_Column2' не задан!</color>", this);
            if (Item_Column3 == null) Debug.Log("<color=red>MG_RowItems_ResourceType Awake(): 'Item_Column3' не задан!</color>", this);
            if (Item_Column4 == null) Debug.Log("<color=red>MG_RowItems_ResourceType Awake(): '_item_Column4' не задан!</color>", this);
        }
        #endregion Методы UNITY

        #region Публичные методы
        public void SetInfo(MG_HexResourceSO data_column1, MG_HexResourceSO data_column2, MG_HexResourceSO data_column3, MG_HexResourceSO data_column4)
        {
            Item_Column1.SetInfo(data_column1);
            Item_Column2.SetInfo(data_column2);
            Item_Column3.SetInfo(data_column3);
            Item_Column4.SetInfo(data_column4);
        }

        public void UpdateBackground(Color backgroundColor_column1, Color backgroundColor_column2, Color backgroundColor_column3, Color backgroundColor_column4)
        {
            Item_Column1.UpdateBackground(backgroundColor_column1);
            Item_Column2.UpdateBackground(backgroundColor_column2);
            Item_Column3.UpdateBackground(backgroundColor_column3);
            Item_Column4.UpdateBackground(backgroundColor_column4);
        }
        #endregion Публичные методы

        #region Личные методы

        #endregion Личные методы
    }
}
