using UnityEngine;

public abstract class MG_EventMessage
{
    public string MessageText { get; protected set; }
    public Vector2Int Position { get; protected set; }
    public Sprite Icon { get; protected set; }
}

public class MG_BuildingConstructedMessage : MG_EventMessage
{
    public MG_BuildingConstructedMessage(string buildingName, Vector2Int position, Sprite icon)
    {
        Position = position;
        Icon = icon;
        MessageText = $"Завершено строительство: {buildingName}";
    }
}

public class MG_BuildingDeactivatedMessage : MG_EventMessage
{
    public MG_BuildingDeactivatedMessage(string buildingName, Vector2Int position, Sprite icon)
    {
        Position = position;
        Icon = icon;
        MessageText = $"Здание отключено: {buildingName}";
    }
}

public class MG_UnitCreatedMessage : MG_EventMessage
{
    public MG_UnitCreatedMessage(string unitName, Vector2Int position, Sprite icon)
    {
        Position = position;
        Icon = icon;
        MessageText = $"Юнит создан: {unitName}";
    }
}

public class MG_UnitCreationOnPauseMessage : MG_EventMessage
{
    public MG_UnitCreationOnPauseMessage(string unitName, Vector2Int position, Sprite icon)
    {
        Position = position;
        Icon = icon;
        MessageText = $"Создание на паузе! Нет свободного места: {unitName}";
    }
}