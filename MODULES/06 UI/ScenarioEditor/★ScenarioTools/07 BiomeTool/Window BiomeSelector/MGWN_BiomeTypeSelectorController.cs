using MG_HexGameTBS.Map;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MG_HexGameTBS.UI.ScenarioEditor
{
    public class MGWN_BiomeTypeSelectorController : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты
        //[PropertyOrder(-2), BoxGroup("Необходимые модули"), Required(InfoMessageType.Error), SerializeField] private MG_HexCellTypeLibrary _hexCellTypeLibrary;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGWN_BiomeTypeSelectorView _view;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля
        [SerializeField, ReadOnly] List<(MG_HexBiomeInfo, MG_HexBiomeInfo, MG_HexBiomeInfo, MG_HexBiomeInfo)> _data = new List<(MG_HexBiomeInfo, MG_HexBiomeInfo, MG_HexBiomeInfo, MG_HexBiomeInfo)>();
        [SerializeField, ReadOnly] List<MG_RowItems_BiomeType> _rows = new List<MG_RowItems_BiomeType>();
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MG_HexBiomeInfo _chosentItem;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _dataIsGenerated = false;
        #endregion Поля

        #region Методы UNITY
        private void Awake()
        {
            //if (_hexCellTypeLibrary == null) Debug.Log("<color=red>MGWN_BiomeTypeSelectorController Awake(): '_hexRiverLibrary' не задан!</color>", this);
            if (_view == null) Debug.Log("<color=red>MGWN_BiomeTypeSelectorController Awake(): '_view' не задан!</color>", this);
        }

        private void Start()
        {
            _view.ScrollView.ItemCallback = PopulateItem;

            Hide();
        }
        #endregion Методы UNITY

        #region Публичные методы
        public void Show(MG_HexBiomeInfo chosen)
        {
            _chosentItem = chosen;
            _view.Show();

            if (_dataIsGenerated == false)
            {
                Clear();
                RetrieveData();
            }
            else
            {
                ResetColors();
            }
        }
        public void Hide()
        {
            _view.Hide();
        }
        #endregion Публичные методы

        #region Личные методы
        private void RetrieveData()
        {
            _data.Clear();
            int itemCount = 0;

            var allItems = MG_HexBiomeInfoLibrary.Instance.Items;
            int librarySize = allItems.Count;

            for (int rowCount = 0; rowCount < (int)System.Math.Ceiling((double)librarySize / 4); ++rowCount)
            {
                MG_HexBiomeInfo Data_Column1 = null;
                MG_HexBiomeInfo Data_Column2 = null;
                MG_HexBiomeInfo Data_Column3 = null;
                MG_HexBiomeInfo Data_Column4 = null;

                for (int column = 0; column < 4; column++)
                {
                    if (itemCount < librarySize)
                    {
                        MG_HexBiomeInfo item = allItems[itemCount];

                        if (column == 0)
                        {
                            Data_Column1 = item;
                        }
                        else if (column == 1)
                        {
                            Data_Column2 = item;
                        }
                        else if (column == 2)
                        {
                            Data_Column3 = item;
                        }
                        else// if (column == 3)
                        {
                            Data_Column4 = item;
                        }

                        itemCount++;
                    }
                    else
                    {
                        break;
                    }
                }


                _data.Add((Data_Column1, Data_Column2, Data_Column3, Data_Column4));
            }

            _view.ScrollView.RowCount = _data.Count;

            _dataIsGenerated = true;
        }

        private void PopulateItem(RecyclingListViewItem item, int rowIndex)
        {
            Color backgroundColor_column1 = Color.white;
            Color backgroundColor_column2 = Color.white;
            Color backgroundColor_column3 = Color.white;
            Color backgroundColor_column4 = Color.white;

            if (_chosentItem != null)
            {
                backgroundColor_column1 = _chosentItem == _data[rowIndex].Item1 ? Color.green : Color.white;
                backgroundColor_column2 = _chosentItem == _data[rowIndex].Item2 ? Color.green : Color.white;
                backgroundColor_column3 = _chosentItem == _data[rowIndex].Item3 ? Color.green : Color.white;
                backgroundColor_column4 = _chosentItem == _data[rowIndex].Item4 ? Color.green : Color.white;
            }

            var row = item as MG_RowItems_BiomeType;
            _rows.Add(row);
            row.SetInfo(_data[rowIndex].Item1, _data[rowIndex].Item2, _data[rowIndex].Item3, _data[rowIndex].Item4);
            row.UpdateBackground(backgroundColor_column1, backgroundColor_column2, backgroundColor_column3, backgroundColor_column4);
        }

        private void Clear()
        {
            _view.ScrollView.Clear();
        }

        private void ResetColors()
        {
            foreach (var row in _rows)
            {

                Color backgroundColor_column1 = Color.white;
                Color backgroundColor_column2 = Color.white;
                Color backgroundColor_column3 = Color.white;
                Color backgroundColor_column4 = Color.white;

                if (_chosentItem != null)
                {
                    backgroundColor_column1 = _chosentItem == row.Item_Column1.Type ? Color.green : Color.white;
                    backgroundColor_column2 = _chosentItem == row.Item_Column2.Type ? Color.green : Color.white;
                    backgroundColor_column3 = _chosentItem == row.Item_Column3.Type ? Color.green : Color.white;
                    backgroundColor_column4 = _chosentItem == row.Item_Column4.Type ? Color.green : Color.white;
                }
                row.UpdateBackground(backgroundColor_column1, backgroundColor_column2, backgroundColor_column3, backgroundColor_column4);
            }
        }
        #endregion Личные методы
    }
}
