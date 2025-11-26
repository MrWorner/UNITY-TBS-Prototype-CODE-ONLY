using UnityEngine;

namespace MG_HexGameTBS.Combat
{
    [CreateAssetMenu(fileName = "UnitStats_", menuName = "--->MG_Hex/MG_UnitStatsSO", order = 53)]
    public class UnitStatsSO : ScriptableObject
    {
        [Header("Identity")]
        public string unitId;
        public string displayName;
        public Sprite icon;
        [TextArea] public string description;

        [Header("Base per-person stats (one member of the squad)")]
        public float individualMaxHealth = 10f;    // health per soldier
        public float individualArmorInfantry = 0f; // used if attacked by antiInfantry
        public float individualArmorVehicle = 0f;
        public float individualArmorAirLow = 0f;
        public float individualArmorAirHigh = 0f;

        [Range(0f, 1f)] public float stealth = 0f;
        [Range(0.5f, 1.5f)] public float sizeFactor = 1f;
        [Range(0.5f, 1.5f)] public float accuracyModifier = 1f;

        [Header("Squad defaults")]
        public int defaultCount = 6; // typical number of people in squad
        public int maxCount = 12;

        [Header("Tactics")]
        public int initiative = 10;
        public float optics = 1f;

        [Header("Weapons (one or several)")]
        public WeaponSO[] weapons;

        [Header("Experience / Morale defaults")]
        public float baseMorale = 1.0f; // 0..1 scale
        public float moraleDecayOnCasualty = 0.12f; // how much morale falls when a member dies
        public float moraleRecoveryPerRound = 0.03f; // recovery per round if safe

        public int baseXPPerKill = 10;
        public int xpToVeteran = 100; // xp threshold to veteran
        public float veteranDamageBonus = 0.15f; // bonus to damage if veteran
    }
}
