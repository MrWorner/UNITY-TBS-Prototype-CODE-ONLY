using MG_HexGameTBS.Map;
using MG_HexGameTBS.Minimap;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace MG_HexGameTBS.RestrictionCameraArea
{
    public class MG_RestrictionCameraArea : MonoBehaviour
    {
        private static MG_RestrictionCameraArea _instance;

        #region Поля: Необходимые модули
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Tilemap _groundTilemap;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Collider2D _collider2D;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] Camera _mainCamera;
        //[PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] GameObject _mainCameraGameObject;
        #endregion Поля: Необходимые модули

        #region Поля и Свойства
        //[BoxGroup("Debug"), ReadOnly, SerializeField] GameObject _NE_obj;
        [BoxGroup("Debug"), ReadOnly, SerializeField] GameObject _SE_obj;
        //[BoxGroup("Debug"), ReadOnly, SerializeField] GameObject _SW_obj;
        [BoxGroup("Debug"), ReadOnly, SerializeField] GameObject _NW_obj;
        [BoxGroup("Debug"), ReadOnly, SerializeField] bool initializated = false;

        public Collider2D Collider2D { get => _collider2D; }
        #endregion Поля и Свойства

        #region Методы UNITY
        void Awake()
        {
            if (_instance == null)
                _instance = this;
            else
                Debug.Log("<color=red>MG_RestrictionCameraArea Awake(): найден лишний MG_MiniMap!</color>");

            if (_map == null) Debug.Log("<color=red>MG_RestrictionCameraArea Awake(): 'map' не прикреплен!</color>");
            if (_groundTilemap == null) Debug.Log("<color=red>MG_RestrictionCameraArea Awake(): '_groundTilemap' не прикреплен!</color>");
            if (_collider2D == null) Debug.Log("<color=red>MG_RestrictionCameraArea Awake(): '_collider2D' не прикреплен!</color>");
            if (_mainCamera == null) Debug.Log("<color=red>MG_RestrictionCameraArea Awake(): '_mainCamera' не прикреплен!</color>");
        }
        #endregion Методы UNITY

        #region Публичные методы
        public void Init()
        {
            CreateBoundsPositions();
            SetBoundsPosition();
            SetCollider();

            if (!initializated) initializated = true;
        }

        public void CheckAndRestrictCamera()
        {
            float vertExtent = _mainCamera.orthographicSize;
            float horizExtent = vertExtent * Screen.width / Screen.height;

            vertExtent = 0f;
            horizExtent = 0f;

            Vector3 linkedCameraPos = _mainCamera.transform.position;
            Bounds areaBounds = _collider2D.bounds;

            _mainCamera.gameObject.transform.position = new Vector3(
                Mathf.Clamp(linkedCameraPos.x, areaBounds.min.x + horizExtent, areaBounds.max.x - horizExtent),
                Mathf.Clamp(linkedCameraPos.y, areaBounds.min.y + vertExtent, areaBounds.max.y - vertExtent),
                linkedCameraPos.z);
        }
        #endregion Публичные методы

        #region Личные методы
        private void CreateBoundsPositions()
        {
            if (initializated) return;

            //_NE_obj = new GameObject("NE (dynamically created)");
            _SE_obj = new GameObject("SE (dynamically created)");
            //_SW_obj = new GameObject("SW (dynamically created)");
            _NW_obj = new GameObject("NW (dynamically created)");

            //_NE_obj.transform.SetParent(this.transform);
            _SE_obj.transform.SetParent(this.transform);
            //_SW_obj.transform.SetParent(this.transform);
            _NW_obj.transform.SetParent(this.transform);

            //_NE_obj.SetActive(false);
            _SE_obj.SetActive(false);
            //_SW_obj.SetActive(false);
            _NW_obj.SetActive(false);
        }

        private void SetBoundsPosition()
        {
            MG_HexCellData cell;

            //cell = _finalMap.GetCellData(new Vector3Int(0, 0, 0));
            //_SW_obj.transform.position = cell.worldPos;

            //cell = _finalMap.GetCellData(new Vector3Int(_finalMap.Size.x - 1, _finalMap.Size.y - 1, 0));
            //_NE_obj.transform.position = cell.worldPos;

            cell = _map.GetCellData(new Vector3Int(_map.Size.x - 1, 0, 0));
            _SE_obj.transform.position = cell.worldPos;

            cell = _map.GetCellData(new Vector3Int(0, _map.Size.y - 1, 0));
            _NW_obj.transform.position = cell.worldPos;
        }

        private void SetCollider()
        {
            Transform transform = GetComponent<Transform>();
            BoxCollider2D boxCollider2D = GetComponent<BoxCollider2D>();

            Vector2 northWest = _NW_obj.transform.position;
            Vector2 southEast = _SE_obj.transform.position;

            // Масштабирование в мировых координатах
            Vector3 scale = transform.lossyScale;

            // Рассчитываем размеры BoxCollider2D в мировых координатах
            Vector2 size = new Vector2(Mathf.Abs(southEast.x - northWest.x), Mathf.Abs(southEast.y - northWest.y));
            size.x *= scale.x;
            size.y *= scale.y;

            // Рассчитываем центр BoxCollider2D в мировых координатах
            Vector2 center = new Vector2(northWest.x + size.x / 2, northWest.y - size.y / 2);
            center.x += transform.position.x;
            center.y += transform.position.y;

            // Устанавливаем размер и центр BoxCollider2D
            boxCollider2D.size = size;
            boxCollider2D.offset = center - (Vector2)transform.position;
        }

        #endregion Личные методы
    }
}