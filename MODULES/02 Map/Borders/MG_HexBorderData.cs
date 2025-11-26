using MG_HexGameTBS.PlaybleObjects;

namespace MG_HexGameTBS.PlayerBorder
{
    public struct MG_HexBorderData
    {
        #region Поля
        private MG_HexBorder _type;
        private MG_Faction _faction;
        #endregion Поля

        #region Свойства
        public MG_HexBorder Type { get => _type; }
        public MG_Faction Faction { get => _faction; }
        #endregion Свойства

        #region Конструктор
        public MG_HexBorderData(MG_HexBorder type, MG_Faction ownerSide)
        {
            _faction = ownerSide;
            _type = type;
        }
        #endregion Конструктор

        #region Публичные метод
        public BorderDirection GetDirection()
        {
            return _type.Id;
        }
        #endregion Публичные методы
    }
}
