using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MGUI_RiverBetweenCellsToolMainView : MonoBehaviour
{
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private GameObject _canvas;

    private void Awake()
    {
        if (_canvas == null) Debug.Log("<color=red>MGUI_RiverBetweenCellsToolMainView Awake(): '_canvas_Window' не задан!</color>", this);

        _canvas.SetActive(false);
    }

    public void Show()
    {
        _canvas.SetActive(true);
    }


    public void Hide()
    {
        _canvas.SetActive(false);
    }
}
