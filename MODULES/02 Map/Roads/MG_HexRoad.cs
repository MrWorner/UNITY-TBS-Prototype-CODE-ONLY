/////////////////////////////////////////////////////////////////////////////////
//
//	MG_HexRoad.cs
//	Автор: MaximGodyna
//  GitHub: https://github.com/MrWorner
//	
//	Описание:	Скриптовый объект дороги
//			    
/////////////////////////////////////////////////////////////////////////////////

using MG_Base.Common;
using MG_HexGameTBS.GameManager;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace MG_HexGameTBS.Road
{
    [CreateAssetMenu(fileName = "hexRoad_", menuName = "--->MG_Hex/MG_HexRoad", order = 51)]
    public class MG_HexRoad : ScriptableObject, IEquatableUID<MG_HexRoad>
    {
        [SerializeField] private string _id = "";
        [SerializeField] private RoadDirection _direction = RoadDirection.None;
        [SerializeField] private Tile _tile;
        [SerializeField] private RoadCategory _roadCategory = RoadCategory.None;

        public string Id { get => _id; }

        public bool IsEmpty()
        {
            return _direction == RoadDirection.None;
        }

        public Tile Tile { get => _tile; }
        public RoadDirection Direction { get => _direction; }
        public RoadCategory RoadCategory { get => _roadCategory; }

        #region МЕТОДЫ ИНТЕРФЕЙСА "IEquatableUID"
        public bool EqualsUID(MG_HexRoad other)
        {
            return _id == other._id;
        }

        [Button]
        public void GenerateUID()
        {
            _id = _roadCategory + "_" + _direction;
        }
        #endregion МЕТОДЫ ИНТЕРФЕЙСА "IEquatableUID"


        [Button]
        private void SetDirectionByFileName()
        {
            string fileName = name.Replace("hexRoad_", ""); // Убираем префикс
            int underscoreIndex = fileName.LastIndexOf('_'); // Ищем последний символ '_'

            if (underscoreIndex != -1 && underscoreIndex < fileName.Length - 1)
            {
                string directionString = fileName.Substring(underscoreIndex + 1); // Берем подстроку после '_'

                if (Enum.TryParse(directionString, out RoadDirection direction))
                {
                    _direction = direction;
                }
            }
        }

        [Button]
        private void SetRoadTypeByFileName()
        {
            string fileName = name.Replace("hexRoad_", ""); // Убираем префикс

            if (!string.IsNullOrEmpty(fileName))
            {
                string[] parts = fileName.Split('_'); // Разбиваем строку по символу '_'

                if (parts.Length > 0)
                {
                    string TypeString = parts[0]; // Получаем первую часть после разбиения

                    if (Enum.TryParse(TypeString, out RoadCategory roadType))
                    {
                        _roadCategory = roadType;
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
            string[] assetGUIDs = UnityEditor.AssetDatabase.FindAssets("t:MG_HexRoad");

            foreach (string guid in assetGUIDs)
            {
                string assetPath = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                MG_HexRoad asset = UnityEditor.AssetDatabase.LoadAssetAtPath<MG_HexRoad>(assetPath);

                if (asset != null)
                {
                    UnityEditor.Undo.RecordObject(asset, "Fix Data");

                    asset.SetDirectionByFileName();
                    asset.SetRoadTypeByFileName();
                    asset.FindAndSetTileByFileName();
                    asset.GenerateUID();

                    UnityEditor.EditorUtility.SetDirty(asset);
                }
            }
        }
#endif
    }
}