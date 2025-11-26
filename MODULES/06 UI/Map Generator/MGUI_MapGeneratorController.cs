using MG_HexGameTBS.Control.Strategy;
using NW_GlobalMap.MG_HexGameTBS.MapGenerator;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityRandom = UnityEngine.Random;

namespace MG_HexGameTBS.MapGenerator
{
    public class MGUI_MapGeneratorController : MonoBehaviour
    {
        #region Поля: Необходимые модули/компоненты
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_MapGeneratorView _view;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MGUI_LandPatternController _landPatternController;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_MapGenerator_LandPattern _mapGenerator_LandPattern;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_MapGenerator_TerrainCreator _mapGenerator_TerrainCreator;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_MapGenerator_BiomeCreator _mapGenerator_BiomeCreator;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private MG_MouseS_GlobalMapControl _mouseS_GlobalMapControl;
        #endregion Поля: Необходимые модули/компоненты

        #region Поля

        #endregion Поля

        private void Awake()
        {
            if (_view == null) Debug.Log("<color=red>MGUI_MapGeneratorController Awake(): '_view' не задан!</color>", this);
            if (_landPatternController == null) Debug.Log("<color=red>MGUI_MapGeneratorController Awake(): '_landPatternController' не задан!</color>", this);
            if (_mapGenerator_LandPattern == null) Debug.Log("<color=red>MGUI_MapGeneratorController Awake(): '_mapGenerator_LandPattern' не задан!</color>", this);
            if (_mapGenerator_TerrainCreator == null) Debug.Log("<color=red>MGUI_MapGeneratorController Awake(): '_mapGenerator_TerrainCreator' не задан!</color>", this);
            if (_mapGenerator_BiomeCreator == null) Debug.Log("<color=red>MGUI_MapGeneratorController Awake(): '_mapGenerator_BiomeCreator' не задан!</color>", this);
            if (_mouseS_GlobalMapControl == null) Debug.Log("<color=red>MGUI_MapGeneratorController Awake(): '_mouseS_GlobalMapControl' не задан!</color>", this);

            _view.Button_Random.onClick.AddListener(() => Pressed());
            _view.Button_Generate.onClick.AddListener(() => StartGenerationPreview());
            _view.Button_Next.onClick.AddListener(() => OnPressedNextOrBack(MGUI_MapGeneratorView.Window.SecondStep));
            _view.Button_Preview.onClick.AddListener(() => OnPressedPreview());
            _view.Button_ReturnToMapGenerator.onClick.AddListener(() => OnPressedReturnToGeneratorWindow());
            _view.Button_CloseMapGenerator.onClick.AddListener(() => OnPressedCloseMapGeneratorWindow());

            _view.Toggle_CutWater.onValueChanged.AddListener(OnToggleCutWaterChanged);

            _view.Slider_SizeOfLandPattern.onValueChanged.AddListener(OnSliderMoved_SizeOfLandPattern);
            _view.Slider_Iterations.onValueChanged.AddListener(OnSliderMoved_Iterations);

            _mapGenerator_LandPattern.OnResultDone += OnPreviewGenerated;
            _mapGenerator_LandPattern.OnUpdatedFinalSize += OnUpdatedMapInfo;

            _landPatternController.Init(_view.Slider_SizeOfLandPattern);

            _view.Button_Back_SecondStep.onClick.AddListener(() => OnPressedNextOrBack(MGUI_MapGeneratorView.Window.FirstStep));
            _view.Button_Next_SecondStep.onClick.AddListener(() => OnPressedNextOrBack(MGUI_MapGeneratorView.Window.ThirdStep));
            _view.Button_GeneratePreview_SecondStep.onClick.AddListener(() => StartGenerationPreview_SecondStep());
            _view.Button_GenerateMap_SecondStep.onClick.AddListener(() => StartGenerationMap_SecondStep());
            _mapGenerator_TerrainCreator.OnResultDone += OnPreviewGenerated_SecondStep;

            _view.Button_GenerateMap_ThirdStep.onClick.AddListener(() => StartGenerationMap_ThirdStep());
            _view.Button_GeneratePreview_ThirdStep.onClick.AddListener(() => StartGenerationPreview_ThirdStep());
            _view.Button_Back_ThirdStep.onClick.AddListener(() => OnPressedNextOrBack(MGUI_MapGeneratorView.Window.SecondStep));
            _view.Button_Next_ThirdStep.onClick.AddListener(() => OnPressedNextOrBack(MGUI_MapGeneratorView.Window.ThirdStep));
            _mapGenerator_BiomeCreator.OnResultDone += OnPreviewGenerated_ThirdStep;

            ///_view.Image_MapPreview_ThirdStep
        }

        private void Start()
        {
            _mapGenerator_LandPattern.SetInitialSize(2, 2);
            _mapGenerator_LandPattern.SetIterationAmount(2);
            StartGenerationPreview();

            //_view.HideMainCanvas();
            //_view.ShowCanvasShowMapGenerator();
            HideUI();

            _mouseS_GlobalMapControl.StrategyActived += HideUI;
            _mouseS_GlobalMapControl.StrategyDeactivated += ShowUI;
        }

        private void ShowUI()
        {
            _view.ShowCanvasShowMapGenerator();
        }

        private void HideUI()
        {
            _view.HideCanvasShowMapGenerator();
        }

        private void OnPressedPreview()
        {
            _view.HideWindowCanvas();
            _view.ShowCanvasShowMapGenerator();
            _mapGenerator_LandPattern.GenerateMap();
        }

        private void OnPressedReturnToGeneratorWindow()
        {
            _view.ShowWindowCanvas();
            _view.ShowCanvasHideMapGenerator();
            _view.HideCanvasShowMapGenerator();
        }

        private void OnPressedCloseMapGeneratorWindow()
        {
            _view.HideWindowCanvas();
            _view.HideCanvasHideMapGenerator();
            _view.ShowCanvasShowMapGenerator();
        }

        private void OnToggleCutWaterChanged(bool value)
        {
            _mapGenerator_LandPattern.CutBoringWater = value;
        }

        private void OnPreviewGenerated(Sprite sprite)
        {
            _view.Image_MapPreview.sprite = sprite;
            _view.Image_MapPreview_SecondStep.sprite = sprite;
            _view.Image_MapPreview_ThirdStep.sprite = sprite;
        }

        private void OnPreviewGenerated_SecondStep(Sprite sprite)
        {
            _view.Image_MapPreview_SecondStep.sprite = sprite;
            _view.Image_MapPreview_ThirdStep.sprite = sprite;
        }

        private void OnPreviewGenerated_ThirdStep(Sprite sprite)
        {
            _view.Image_MapPreview_ThirdStep.sprite = sprite;
        }

        private void OnSliderMoved_SizeOfLandPattern(float value)
        {
            int intValue = (int)value;
            _mapGenerator_LandPattern.SetInitialSize(intValue, intValue);
        }

        private void OnSliderMoved_Iterations(float value)
        {
            int intValue = (int)value;
            _mapGenerator_LandPattern.SetIterationAmount(intValue);
            _view.SetText_Iterations("" + intValue);
        }

        private void OnUpdatedMapInfo()
        {
            _view.SetText_MapSize_Height("" + _mapGenerator_LandPattern.FinalSize.x);
            _view.SetText_MapSize_Width("" + _mapGenerator_LandPattern.FinalSize.y);
            _view.SetText_TotalCells("" + (_mapGenerator_LandPattern.FinalSize.x * _mapGenerator_LandPattern.FinalSize.y));
        }

        private void Pressed()
        {

        }

        private void OnPressedNextOrBack(MGUI_MapGeneratorView.Window step)
        {
            _view.ShowWindow(step);
        }

        private void StartGenerationPreview()
        {
            var pattern = _landPatternController.GetColorMap();
            _mapGenerator_LandPattern.StartGeneration(pattern);
        }

        private void StartGenerationPreview_SecondStep()
        {
            var finalMap = _mapGenerator_LandPattern.FinalMap;

            _mapGenerator_TerrainCreator.GenerateTerrainMap(finalMap);
            _mapGenerator_TerrainCreator.GeneratePreview();
        }

        private void StartGenerationMap_SecondStep()
        {
            _view.HideWindowCanvas();
            _view.ShowCanvasShowMapGenerator();
            _mapGenerator_TerrainCreator.ApplyCompleteResultToMap();
        }

        private void StartGenerationPreview_ThirdStep()
        {
            _mapGenerator_BiomeCreator.GenerateBiomeMap(_mapGenerator_LandPattern.FinalSize);
            _mapGenerator_BiomeCreator.ApplyBiomeMapToTerrain(_mapGenerator_TerrainCreator.ResultMap);
            _mapGenerator_BiomeCreator.CreateSpriteByCompletedResult();
        }

        private void StartGenerationMap_ThirdStep()
        {
            _view.HideWindowCanvas();
            _view.ShowCanvasShowMapGenerator();
            _mapGenerator_BiomeCreator.ApplyMapByCompletedResults();
        }

    }
}