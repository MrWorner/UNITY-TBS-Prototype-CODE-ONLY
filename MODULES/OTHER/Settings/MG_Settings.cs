using Obvious.Soap;
using Sirenix.OdinInspector;
using UnityEngine;

namespace MG_HexGameTBS
{
    public class MG_Settings : MonoBehaviour
    {
        #region Поля: Required
        [BoxGroup("SETTINGS"), SerializeField] private FloatReference _movementAnimationSpeed;
        [BoxGroup("SETTINGS"), SerializeField] private BoolReference _Debug_ForceShowColordebug;
        [BoxGroup("SETTINGS"), SerializeField] private IntReference _Map_ObjectTilemapSpriteOrder;

        [BoxGroup("SETTINGS"), SerializeField] private FloatReference _CameraWheelZoomer_zoomMin;
        [BoxGroup("SETTINGS"), SerializeField] private FloatReference _CameraWheelZoomer_zoomMax;
        #endregion Поля: Required

        #region Поля
        private static MG_Settings _instance;
        #endregion Поля

        #region Свойства
        public static float MovementAnimationSpeed { get => Instance._movementAnimationSpeed.Value; }
        public static float CameraWheelZoomer_zoomMin { get => Instance._CameraWheelZoomer_zoomMin.Value; }
        public static float CameraWheelZoomer_zoomMax { get => Instance._CameraWheelZoomer_zoomMax.Value; }
        public static bool Debug_ForceShowColordebug { get => Instance._Debug_ForceShowColordebug.Value; }
        public static IntReference Map_ObjectTilemapSpriteOrder { get => Instance._Map_ObjectTilemapSpriteOrder; set => Instance._Map_ObjectTilemapSpriteOrder = value; }

        // Безопасное свойство Instance
        public static MG_Settings Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindFirstObjectByType<MG_Settings>();
                }
                return _instance;
            }
        }
        #endregion Свойства

        #region Методы UNITY
        private void Awake()
        {
            Application.targetFrameRate = 90;

            if (_instance != null && _instance != this)
            {
                DebugUtils.LogInstanceAlreadyExists(this, _instance);
                //Destroy(gameObject);
                return;
            }

            _instance = this;
            ///DontDestroyOnLoad(gameObject);

            if (_movementAnimationSpeed == null) DebugUtils.LogMissingReference(this, nameof(_movementAnimationSpeed));
            if (_Debug_ForceShowColordebug == null) DebugUtils.LogMissingReference(this, nameof(_Debug_ForceShowColordebug));
            if (_Map_ObjectTilemapSpriteOrder == null) DebugUtils.LogMissingReference(this, nameof(_Map_ObjectTilemapSpriteOrder));
            if (_CameraWheelZoomer_zoomMin == null) DebugUtils.LogMissingReference(this, nameof(_CameraWheelZoomer_zoomMin));
            if (_CameraWheelZoomer_zoomMax == null) DebugUtils.LogMissingReference(this, nameof(_CameraWheelZoomer_zoomMax));
        }
        #endregion Методы UNITY

        #region Публичные методы
        #endregion Публичные методы

        #region Приватные методы
        #endregion Приватные методы
    }
}
