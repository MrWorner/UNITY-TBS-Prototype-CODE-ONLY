using MG_Base.Common;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityRandom = UnityEngine.Random;

namespace MG_HexGameTBS.EarthquakeTrench
{
	[CreateAssetMenu(fileName = "hexEarthquakeTrench_", menuName = "--->MG_Hex/MG_HexEarthquakeTrenchType", order = 51)]
	public class MG_HexEarthquakeTrenchType : ScriptableObject, IEquatableUID<MG_HexEarthquakeTrenchType>
	{
        [SerializeField] private string _id = "";
        [SerializeField] private EarthquakeTrenchDirection _direction = EarthquakeTrenchDirection.None;
        [SerializeField] private Tile _tile;

        public string Id { get => _id; }

        public bool IsEmpty()
        {
            return _direction == EarthquakeTrenchDirection.None;
        }

        public Tile Tile { get => _tile; }
        public EarthquakeTrenchDirection Direction { get => _direction; }

        #region МЕТОДЫ ИНТЕРФЕЙСА "IEquatableUID"
        public bool EqualsUID(MG_HexEarthquakeTrenchType other)
        {
            return _id == other._id;
        }

        [Button]
        public void GenerateUID()
        {
            _id = "" + _direction;
        }
        #endregion МЕТОДЫ ИНТЕРФЕЙСА "IEquatableUID"

        [Button]
        private void SetDirectionByFileName()
        {
            string fileName = name.Replace("hexEarthquakeTrench", ""); // Убираем префикс
            int underscoreIndex = fileName.LastIndexOf('_'); // Ищем последний символ '_'

            if (underscoreIndex != -1 && underscoreIndex < fileName.Length - 1)
            {
                string directionString = fileName.Substring(underscoreIndex + 1); // Берем подстроку после '_'

                if (Enum.TryParse(directionString, out EarthquakeTrenchDirection direction))
                {
                    _direction = direction;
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
            string[] assetGUIDs = UnityEditor.AssetDatabase.FindAssets("t:MG_HexEarthquakeTrenchType");

            foreach (string guid in assetGUIDs)
            {
                string assetPath = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                MG_HexEarthquakeTrenchType asset = UnityEditor.AssetDatabase.LoadAssetAtPath<MG_HexEarthquakeTrenchType>(assetPath);

                if (asset != null)
                {
                    UnityEditor.Undo.RecordObject(asset, "Fix Data");

                    asset.SetDirectionByFileName();
                    asset.FindAndSetTileByFileName();
                    asset.GenerateUID();

                    UnityEditor.EditorUtility.SetDirty(asset);
                }
            }
        }
#endif
    }
}
