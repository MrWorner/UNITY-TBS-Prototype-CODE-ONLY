/////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexRiverType.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Скриптовый объект реки
//			    
/////////////////////////////////////////////////////////////////////////////////

using MG_Base.Common;
using MG_HexGameTBS.GameManager;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace MG_HexGameTBS.River
{
    [CreateAssetMenu(fileName = "hexRiver_", menuName = "--->MG_Hex/MG_HexRiverType", order = 51)]
    public class MG_HexRiverType : ScriptableObject, IEquatableUID<MG_HexRiverType>
    {
        [SerializeField] private string _id = "";
        [SerializeField] private RiverDirection _direction = RiverDirection.None;
        [SerializeField] private Tile _tile;
        [SerializeField] private LiquidType _liquidType = LiquidType.None;

        public string Id { get => _id; }

        public bool IsEmpty()
        {
            return _direction == RiverDirection.None;
        }

        public Tile Tile { get => _tile; }
        public RiverDirection Direction { get => _direction; }
        public LiquidType LiquidType { get => _liquidType; }

        #region МЕТОДЫ ИНТЕРФЕЙСА "IEquatableUID"
        public bool EqualsUID(MG_HexRiverType other)
        {
            return _id == other._id;
        }

        [Button]
        public void GenerateUID()
        {
            _id = _liquidType + "_" + _direction;
        }
        #endregion МЕТОДЫ ИНТЕРФЕЙСА "IEquatableUID"


        [Button]
        private void SetDirectionByFileName()
        {
            string fileName = name.Replace("hexRiver_", ""); // Убираем префикс
            int underscoreIndex = fileName.LastIndexOf('_'); // Ищем последний символ '_'

            if (underscoreIndex != -1 && underscoreIndex < fileName.Length - 1)
            {
                string directionString = fileName.Substring(underscoreIndex + 1); // Берем подстроку после '_'

                if (Enum.TryParse(directionString, out RiverDirection direction))
                {
                    _direction = direction;
                }
            }
        }

        [Button]
        private void SetLiquidTypeByFileName()
        {
            string fileName = name.Replace("hexRiver_", ""); // Убираем префикс

            if (!string.IsNullOrEmpty(fileName))
            {
                string[] parts = fileName.Split('_'); // Разбиваем строку по символу '_'

                if (parts.Length > 0)
                {
                    string liquidTypeString = parts[0]; // Получаем первую часть после разбиения

                    if (Enum.TryParse(liquidTypeString, out LiquidType liquidType))
                    {
                        _liquidType = liquidType;
                    }
                }
            }
        }

#if UNITY_EDITOR
        [Button]
        private void FindAndSetTileByFileName()
        {
            string scriptableObjectPath = UnityEditor.AssetDatabase.GetAssetPath(this);
            string fileName = System.IO.Path.GetFileNameWithoutExtension(scriptableObjectPath);

            string[] guids = UnityEditor.AssetDatabase.FindAssets(fileName);
            if (guids.Length > 0)
            {
                foreach (var item in guids)
                {
                    string tilePath = UnityEditor.AssetDatabase.GUIDToAssetPath(item);
                    Tile tile = UnityEditor.AssetDatabase.LoadAssetAtPath<Tile>(tilePath);

                    if (tile && string.Equals(tile.name, fileName, StringComparison.OrdinalIgnoreCase))
                    {
                        _tile = tile;
                        return;
                    }
                }
            }
        }

        [Button]
        private static void FixData()
        {
            string[] assetGUIDs = UnityEditor.AssetDatabase.FindAssets("t:MG_HexRiverType");

            foreach (string guid in assetGUIDs)
            {
                string assetPath = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                MG_HexRiverType asset = UnityEditor.AssetDatabase.LoadAssetAtPath<MG_HexRiverType>(assetPath);

                if (asset != null)
                {
                    UnityEditor.Undo.RecordObject(asset, "Fix Data");

                    asset.SetDirectionByFileName();
                    asset.SetLiquidTypeByFileName();
                    asset.FindAndSetTileByFileName();
                    asset.GenerateUID();

                    UnityEditor.EditorUtility.SetDirty(asset);
                }
            }
        }
#endif
    }
}
