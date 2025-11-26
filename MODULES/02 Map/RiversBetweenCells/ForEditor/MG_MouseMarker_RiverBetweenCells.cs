using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MG_MouseMarker_RiverBetweenCells : MonoBehaviour
{
    #region Поля: необходимые для заполнения
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Sprite _basicRhombSprite;
    [PropertyOrder(-1), BoxGroup("Необходимые компоненты"), Required(InfoMessageType.Error), SerializeField] private Sprite _EraserSprite;
    #endregion Поля: необходимые для заполнения

    #region Методы UNITY
    private void Awake()
    {
        if (_basicRhombSprite == null) Debug.Log("<color=red>MG_MouseMarker_RiverBetweenCells Awake(): '_basicRhombSprite' не задан!</color>", this);
        if (_EraserSprite == null) Debug.Log("<color=red>MG_MouseMarker_RiverBetweenCells Awake(): '_EraserSprite' не задан!</color>", this);

        GetComponent<SpriteRenderer>().sortingOrder = 999;
    }
    #endregion Методы UNITY


    public void SwitchSpriteToBasicRhomb()
    {
        GetComponent<SpriteRenderer>().sprite = _basicRhombSprite;
    }

    public void SwitchSpriteToEraser()
    {
        GetComponent<SpriteRenderer>().sprite = _EraserSprite;
    }

    public void SetColor(Color newColor)
    {
        GetComponent<SpriteRenderer>().color = newColor;
    }

    public Color GetColor()
    {
        return GetComponent<SpriteRenderer>().color;
    }

    public void SetPosition(Vector3 newPos)
    {
        this.transform.position = newPos;
    }

    public void Hide()
    {
        GetComponent<SpriteRenderer>().enabled = false;
    }

    public void Show()
    {
        GetComponent<SpriteRenderer>().enabled = true;
    }
}
