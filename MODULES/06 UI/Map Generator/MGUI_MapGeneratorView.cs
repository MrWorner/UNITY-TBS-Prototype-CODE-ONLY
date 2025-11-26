using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityRandom = UnityEngine.Random;

namespace MG_HexGameTBS.MapGenerator
{
    public class MGUI_MapGeneratorView : MonoBehaviour
    {
        public enum Window { FirstStep, SecondStep, ThirdStep }

        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private GameObject _canvas_Window;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private GameObject _canvas_ShowMapGenerator;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private GameObject _canvas_HideMapGenerator;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private GameObject _canvas_Main;

        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private GameObject _panel_Window_FirstStep;

        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Random;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Generate;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Next;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Preview;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_ReturnToMapGenerator;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_CloseMapGenerator;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Toggle _toggle_CutWater;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Slider _slider_SizeOfLandPattern;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Slider _slider_Iterations;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Image _image_MapPreview;

        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _label_MapSize_Height;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _label_MapSize_Width;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _label_TotalCells;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private TextMeshProUGUI _label_Iterations;

        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private GameObject _panel_Window_SecondStep;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_GeneratePreview_SecondStep;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_GenerateMap_SecondStep;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Next_SecondStep;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Back_SecondStep;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Image _image_MapPreview_SecondStep;

        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private GameObject _panel_Window_ThirdStep;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_GeneratePreview_ThirdStep;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_GenerateMap_ThirdStep;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Next_ThirdStep;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Button _button_Back_ThirdStep;
        [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Image _image_MapPreview_ThirdStep;

        private void Awake()
        {
            if (_canvas_Window == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_canvas_Window' не задан!</color>", this);
            if (_canvas_HideMapGenerator == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_canvas_HideMapGenerator' не задан!</color>", this);
            if (_canvas_ShowMapGenerator == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_canvas_ShowMapGenerator' не задан!</color>", this);
            if (_canvas_Main == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_canvas_Main' не задан!</color>", this);
            if (_button_ReturnToMapGenerator == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_button_ReturnToMapGenerator' не задан!</color>", this);
            if (_button_CloseMapGenerator == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_button_CloseMapGenerator' не задан!</color>", this);
            if (_button_Random == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_button_Random' не задан!</color>", this);
            if (_button_Generate == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_button_Generate' не задан!</color>", this);
            if (_button_Next == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_button_Next' не задан!</color>", this);
            if (_button_Preview == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_button_Preview' не задан!</color>", this);
            if (_toggle_CutWater == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_toggle_CutWater' не задан!</color>", this);
            if (_slider_SizeOfLandPattern == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_slider_SizeOfLandPattern' не задан!</color>", this);
            if (_image_MapPreview == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_image_MapPreview' не задан!</color>", this);
            if (_label_MapSize_Height == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_label_MapSize_Height' не задан!</color>", this);
            if (_label_MapSize_Width == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_label_MapSize_Width' не задан!</color>", this);
            if (_label_TotalCells == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_label_TotalCells' не задан!</color>", this);
            if (_label_Iterations == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_label_Iterations' не задан!</color>", this);
            if (_slider_Iterations == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_slider_Iterations' не задан!</color>", this);

            if (_panel_Window_SecondStep == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_panel_Window_SecondStep' не задан!</color>", this);
            if (_button_GeneratePreview_SecondStep == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_button_GeneratePreview_SecondStep' не задан!</color>", this);
            if (_button_GenerateMap_SecondStep == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_button_GenerateMap_SecondStep' не задан!</color>", this);
            if (_button_Next_SecondStep == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_button_Next_SecondStep' не задан!</color>", this);
            if (_button_Back_SecondStep == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_button_Back_SecondStep' не задан!</color>", this);
            if (_image_MapPreview_SecondStep == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_image_MapPreview_SecondStep' не задан!</color>", this);

            if (_panel_Window_ThirdStep == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_panel_Window_ThirdStep' не задан!</color>", this);
            if (_button_GeneratePreview_ThirdStep == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_button_GeneratePreview_ThirdStep' не задан!</color>", this);
            if (_button_GenerateMap_ThirdStep == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_button_GenerateMap_ThirdStep' не задан!</color>", this);
            if (_button_Next_ThirdStep == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_button_Next_ThirdStep' не задан!</color>", this);
            if (_button_Back_ThirdStep == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_button_Back_ThirdStep' не задан!</color>", this);
            if (_image_MapPreview_ThirdStep == null) Debug.Log("<color=red>MGUI_MapGeneratorView Awake(): '_image_MapPreview_ThirdStep' не задан!</color>", this);
        }

        public Button Button_Preview { get => _button_Preview; }
        public Button Button_Random { get => _button_Random; }
        public Button Button_Generate { get => _button_Generate; }
        public Button Button_Next { get => _button_Next; }
        public Toggle Toggle_CutWater { get => _toggle_CutWater; }
        public Slider Slider_SizeOfLandPattern { get => _slider_SizeOfLandPattern; }
        public Image Image_MapPreview { get => _image_MapPreview; }
        public Slider Slider_Iterations { get => _slider_Iterations; }
        public Button Button_ReturnToMapGenerator { get => _button_ReturnToMapGenerator; }

        public GameObject Panel_Window_SecondStep { get => _panel_Window_SecondStep; }
        public Button Button_GeneratePreview_SecondStep { get => _button_GeneratePreview_SecondStep; }
        public Button Button_GenerateMap_SecondStep { get => _button_GenerateMap_SecondStep; }
        public Button Button_Next_SecondStep { get => _button_Next_SecondStep; }
        public Button Button_Back_SecondStep { get => _button_Back_SecondStep; }
        public Image Image_MapPreview_SecondStep { get => _image_MapPreview_SecondStep; }
        public Button Button_CloseMapGenerator { get => _button_CloseMapGenerator; }
        public GameObject Panel_Window_ThirdStep { get => _panel_Window_ThirdStep; set => _panel_Window_ThirdStep = value; }
        public Button Button_GeneratePreview_ThirdStep { get => _button_GeneratePreview_ThirdStep; set => _button_GeneratePreview_ThirdStep = value; }
        public Button Button_GenerateMap_ThirdStep { get => _button_GenerateMap_ThirdStep; set => _button_GenerateMap_ThirdStep = value; }
        public Button Button_Next_ThirdStep { get => _button_Next_ThirdStep; set => _button_Next_ThirdStep = value; }
        public Button Button_Back_ThirdStep { get => _button_Back_ThirdStep; set => _button_Back_ThirdStep = value; }
        public Image Image_MapPreview_ThirdStep { get => _image_MapPreview_ThirdStep; set => _image_MapPreview_ThirdStep = value; }

        public void ShowWindow(Window window)
        {
            switch (window)
            {
                case Window.FirstStep:
                    _panel_Window_FirstStep.SetActive(true);
                    _panel_Window_SecondStep.SetActive(false);
                    _panel_Window_ThirdStep.SetActive(false);
                    break;
                case Window.SecondStep:
                    _panel_Window_FirstStep.SetActive(false);
                    _panel_Window_SecondStep.SetActive(true);
                    _panel_Window_ThirdStep.SetActive(false);
                    break;
                case Window.ThirdStep:
                    _panel_Window_FirstStep.SetActive(false);
                    _panel_Window_SecondStep.SetActive(false);
                    _panel_Window_ThirdStep.SetActive(true);
                    break;
                default:
                    break;
            }
        }

        public void ShowMainCanvas()
        {
            _canvas_Main.SetActive(true);
        }

        public void HideMainCanvas()
        {
            _canvas_Main.SetActive(false);
        }

        public void ShowWindowCanvas()
        {
            _canvas_Window.SetActive(true);
        }

        public void HideWindowCanvas()
        {
            _canvas_Window.SetActive(false);
        }

        public void ShowCanvasShowMapGenerator()
        {
            _canvas_ShowMapGenerator.SetActive(true);
        }

        public void HideCanvasShowMapGenerator()
        {
            _canvas_ShowMapGenerator.SetActive(false);
        }

        public void ShowCanvasHideMapGenerator()
        {
            _canvas_HideMapGenerator.SetActive(true);
        }

        public void HideCanvasHideMapGenerator()
        {
            _canvas_HideMapGenerator.SetActive(false);
        }

        public void SetText_MapSize_Height(string text)
        {
            _label_MapSize_Height.text = text;
        }
        public void SetText_MapSize_Width(string text)
        {
            _label_MapSize_Width.text = text;
        }
        public void SetText_TotalCells(string text)
        {
            _label_TotalCells.text = text;
        }
        public void SetText_Iterations(string text)
        {
            _label_Iterations.text = text;
        }
    }
}