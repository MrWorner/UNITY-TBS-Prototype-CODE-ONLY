using MG_Base.Control;
using MG_HexGameTBS.Building;
using MG_HexGameTBS.GameManager;
using MG_HexGameTBS.Map;
using MG_HexGameTBS.PlaybleObjects;
using Sirenix.OdinInspector;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace MG_HexGameTBS.Control.Strategy
{
    public class MG_MouseS_BuildingPlacement : MG_MouseStrategy
    {

        public event UnityAction<MG_Building> OnNewConstructionSiteCreated;

        #region Поля: Required
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_GlobalHexMap _map;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_MouseS_GlobalMapControl _globalMapControlStrategy;
        [PropertyOrder(-1), BoxGroup("Required"), Required(InfoMessageType.Error), SerializeField] private MG_GhostBuilding _ghostBuilding;
        #endregion Поля: Required

        #region Поля
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MG_BuildingTypeSO _buildingToPlace;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private MG_Building _constructionYard;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private bool _canPlace = false;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] private Vector2Int _lastCellPos;
        [BoxGroup("DEBUG"), SerializeField] protected bool _ColoredDebug;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] Camera _mainCamera;
        [BoxGroup("DEBUG"), SerializeField, ReadOnly] GameObject _cameraObject;
        #endregion Поля

        #region Свойства
        public static MG_MouseS_BuildingPlacement Instance { get; private set; }
        #endregion Свойства

        #region Методы UNITY
        private void Awake()
        {
            _mainCamera = Camera.main;
            _cameraObject = _mainCamera.gameObject;
            if (Instance == null) { Instance = this; } else { DebugUtils.LogInstanceAlreadyExists(this, Instance); }
            if (_map == null) DebugUtils.LogMissingReference(this, nameof(_map));
            if (_globalMapControlStrategy == null) DebugUtils.LogMissingReference(this, nameof(_globalMapControlStrategy));
            if (_ghostBuilding == null) DebugUtils.LogMissingReference(this, nameof(_ghostBuilding));
        }
        #endregion Методы UNITY

        #region Публичные методы
        public void StartBuildingMode(MG_BuildingTypeSO buildingType, MG_Building constructionYard)
        {
            _buildingToPlace = buildingType;
            _constructionYard = constructionYard;

            if (buildingType)
            {
                ColoredDebug.CLog(gameObject, "<color=green>BuildingPlacement:</color> Включен режим строительства для <color=yellow>{0}</color>. Construction Yard: <color=cyan>{1}</color>.", _ColoredDebug, _buildingToPlace.BuildingName, _constructionYard?.GetCityName() ?? "NONE");
            }
            else
            {
                ColoredDebug.CLog(gameObject, "<color=green>BuildingPlacement:</color> Включен режим строительства для <color=yellow>NULL</color>.", _ColoredDebug);
            }

            MG_GameManager.PlayerController.SetMouseStrategy(this);
        }

        public override void OnStrategyActivated()
        {
            if (_buildingToPlace == null)
            {
                ColoredDebug.CLog(gameObject, "<color=red>BuildingPlacement Error:</color> _buildingToPlace is null on activation!", _ColoredDebug);
                ResetToGlobalStrategy();
                return;
            }
            _ghostBuilding.gameObject.SetActive(true);
            _ghostBuilding.GhostBuildingSpriteRenderer.sprite = _buildingToPlace.BuildingSprite;
            MG_Faction currentPlayer = MG_GameManager.TurnManager.CurrentPlayer;
            if (currentPlayer != null)
            {
                currentPlayer.OnResourceUpdated += HandleResourceChange;
                ColoredDebug.CLog(gameObject, "<color=green>BuildingPlacement:</color> Стратегия активирована. Подписка на ресурсы фракции <color=yellow>{0}</color>.", _ColoredDebug, currentPlayer.name);
            }
        }

        public override void OnStrategyDeactivated()
        {
            _ghostBuilding.gameObject.SetActive(false);

            MG_Faction currentPlayer = MG_GameManager.TurnManager.CurrentPlayer;
            if (currentPlayer != null)
            {
                currentPlayer.OnResourceUpdated -= HandleResourceChange;
                ColoredDebug.CLog(gameObject, "<color=yellow>BuildingPlacement:</color> Стратегия деактивирована. Отписка от ресурсов фракции <color=yellow>{0}</color>.", _ColoredDebug, currentPlayer.name);
            }
        }

        public override void Idling(Vector3 mousePos)
        {
            MG_CameraDragger.CheckAndDisableDrag();

            Vector2Int cellPos = _map.WorldToCellPos(mousePos);
            _lastCellPos = cellPos;
            if (!_map.IsValidCell(cellPos))
            {
                _ghostBuilding.gameObject.SetActive(false);
                return;
            }
            _ghostBuilding.gameObject.SetActive(true);

            _ghostBuilding.transform.position = _map.CellPosToWorld(cellPos);

            UpdateGhostColor();
        }

        public override void LeftClickDown(Vector3 mousePos)
        {
            UpdateGhostColor();
            if (_canPlace)
            {
                if (_buildingToPlace == null)
                {
                    return;
                }

                Vector2Int cellPos = _map.WorldToCellPos(mousePos);
                MG_Faction currentPlayer = MG_GameManager.TurnManager.CurrentPlayer;
                currentPlayer.SpendResources(_buildingToPlace.BuildCost);
                var newBuilding = _map.CreateBuilding(cellPos, _buildingToPlace, currentPlayer, _constructionYard);
                OnNewConstructionSiteCreated?.Invoke(newBuilding);
                ColoredDebug.CLog(gameObject, "<color=green>BuildingPlacement:</color> Здание <color=yellow>{0}</color> построено на <color=lime>{1}</color>. Списаны ресурсы.", _ColoredDebug, _buildingToPlace.BuildingName, cellPos);
            }
            else
            {
                ColoredDebug.CLog(gameObject, "<color=red>BuildingPlacement:</color> Невозможно построить здание здесь.", _ColoredDebug);
            }

        }

        public override void RightClickDown(Vector3 mousePos)
        {
            ColoredDebug.CLog(gameObject, "<color=yellow>BuildingPlacement:</color> Режим строительства отменен правым кликом.", _ColoredDebug);
            ResetToGlobalStrategy();
        }

        public override void LeftClick(Vector3 mousePos) 
        {
            MG_CameraDragger.CheckAndDisableDrag();
        }
        public override void RightClick(Vector3 mousePos)
        {
            MG_CameraDragger.CheckAndDisableDrag();
        }
        public override void MiddleClick(Vector3 mousePos)
        {
            MG_CameraDragger.Drag(_mainCamera, _cameraObject);
        }
        public override void AnyAfter(Vector3 mousePos)
        {
            MG_CameraWheelZoomer_S.ZoomByMouseWeel(_mainCamera);



        }
        public override void AnyBefore(Vector3 mousePos) { }
        #endregion

        #region Личные методы
        private void UpdateGhostColor()
        {
            MG_Faction currentPlayer = MG_GameManager.TurnManager.CurrentPlayer;
            MG_Faction owner = _map.GetBorderOwner(_lastCellPos);
            var resourceCosts = _buildingToPlace.BuildCost.Where(cost => !cost.IsTime()).ToList();
            bool hasResources = currentPlayer.HasEnoughResources(resourceCosts);

            if (owner == currentPlayer && !_map.HasBuildingOnCell(_lastCellPos) && hasResources)
            {
                _ghostBuilding.GhostBuildingSpriteRenderer.color = Color.green;
                _ghostBuilding.GhostBackgroundSpriteRenderer.color = Color.green;
                _canPlace = true;
            }
            else
            {
                _ghostBuilding.GhostBuildingSpriteRenderer.color = Color.red;
                _ghostBuilding.GhostBackgroundSpriteRenderer.color = Color.red;
                _canPlace = false;
            }
        }

        private void HandleResourceChange(MG_Faction.ResourceEntry updatedEntry)
        {
            ColoredDebug.CLog(gameObject, "<color=cyan>BuildingPlacement:</color> Получено обновление ресурсов. Обновление цвета призрака.", _ColoredDebug);
            UpdateGhostColor();
        }

        private void ResetToGlobalStrategy()
        {
            _globalMapControlStrategy.SetJustExitedBuildMode();
            MG_GameManager.PlayerController.SetMouseStrategy(_globalMapControlStrategy);
        }

        private int GetTimeCost(MG_BuildingTypeSO buildingType)
        {
            foreach (var cost in buildingType.BuildCost)
            {
                if (cost.IsTime())
                {
                    return cost.Amount;
                }
            }
            return 0;
        }
        #endregion
    }
}
