using Sirenix.OdinInspector;
using UnityEngine;

namespace MG_HexGameTBS.PlaybleObjects
{
    public class MG_BattlefieldSettings : MonoBehaviour
    {
        private static MG_BattlefieldSettings _instance;

        #region Поля
        [BoxGroup("SETTINGS"), Range(1, 20), SerializeField] private int _columns = 9;
        [BoxGroup("SETTINGS"), Range(1, 20), SerializeField] private int _rows = 6;
        [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
        #endregion Поля

        #region Свойства
        public static MG_BattlefieldSettings Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindFirstObjectByType<MG_BattlefieldSettings>();
                }
                return _instance;
            }
        }
        public int Columns { get => _columns; }
        public int Rows { get => _rows; }
        #endregion Свойства

        #region Методы UNITY
        private void Awake()
        {
            if (!_instance) { _instance = this; } else { DebugUtils.LogInstanceAlreadyExists(this, _instance); }
        }
        #endregion Методы UNITY
    }
}



