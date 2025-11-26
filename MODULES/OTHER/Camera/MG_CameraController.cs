using UnityEngine;
using DG.Tweening;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Map;
using Sirenix.OdinInspector;

namespace MG_HexGameTBS
{
    public class MG_CameraController : MonoBehaviour
    {
        public static MG_CameraController Instance { get; private set; }

        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private Camera _mainCamera;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        #endregion

        #region Поля
        [BoxGroup("SETTINGS"), SerializeField] private float _moveDuration = 0.5f;
        [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
        #endregion

        #region Методы UNITY
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
            if (_mainCamera == null) _mainCamera = Camera.main;
        }

        private void Start()
        {
            if (_map == null) _map = MG_GameManager.GlobalHexMap;
        }
        #endregion

        #region Публичные методы
        public void FocusOnCell(Vector2Int cellPosition)
        {
            if (_map == null)
            {
                ColoredDebug.CLog(gameObject, "<color=red>MG_CameraController:</color> Карта не найдена!", _ColoredDebug);
                return;
            }

            Vector3 realPos = _map.TileMap.CellToWorld((Vector3Int)cellPosition);
            Vector3 finalPosition = new Vector3(realPos.x, realPos.y, _mainCamera.transform.position.z);

            _mainCamera.transform.DOKill();
            _mainCamera.transform.DOMove(finalPosition, _moveDuration).SetEase(Ease.OutCubic);
            ColoredDebug.CLog(gameObject, "<color=cyan>MG_CameraController:</color> Плавное перемещение на ячейку <color=yellow>{0}</color>.", _ColoredDebug, cellPosition);
        }
        #endregion
    }
}