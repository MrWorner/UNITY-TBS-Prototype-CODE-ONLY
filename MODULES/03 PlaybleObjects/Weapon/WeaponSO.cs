using UnityEngine;

namespace MG_HexGameTBS.Combat
{
    public enum WeaponType
    {
        // === Стрелковое оружие ===
        SubmachineGun,      // ПП: Ближний бой, пистолетный патрон
        AssaultRifle,       // Автоматы/карабины: Средняя дистанция, промежуточный патрон
        MachineGun,         // Ручные и единые пулеметы (оружие поддержки отделения)
        HeavyMachineGun,    // Крупнокалиберные пулеметы (могут поражать легкую технику)
        SniperRifle,        // Стандартные снайперские винтовки (против пехоты)
        AntiMaterielRifle,  // Крупнокалиберные снайперские винтовки (против техники и укрытий)

        // === Гранатометы и гранаты ===
        GrenadeLauncher,    // Ручные/подствольные гранатометы (M79, ГП-25)
        ThrownWeapon,       // Метательные гранаты, коктейли Молотова, дымовые шашки

        // === Противотанковое вооружение ===
        AntiTankRocket,     // Неуправляемые РПГ, одноразовые гранатометы (РПГ-7, Муха)
        ATGM,               // ПТРК - Управляемые ракеты (Javelin, Конкурс, Fagot)

        // === Тяжелое вооружение ===
        HeavyGun,           // Пушки танков, орудия БМП, гаубицы (прямая и непрямая наводка)
        Mortar,             // Миномёты (только непрямая наводка)
        Missile,            // Ракетные установки, РСЗО (MLRS)

        // === ПВО ===
        AntiAirLow,         // ПЗРК и зенитные пулеметы (Stinger, Игла, Шилка)
        AntiAirHigh         // Стационарные и мобильные ЗРК (Patriot, С-300)
    }

    public enum SightType
    {
        [InspectorName("Стандартный прицел")]
        IronSights,
        [InspectorName("Оптический прицел")]
        Optical,
        [InspectorName("Ночное видение")]
        NightVision,
        [InspectorName("Тепловизор")]
        Thermal
    }

    public enum MuzzleType
    {
        [InspectorName("Нет")]
        None,
        [InspectorName("Глушитель")]
        Suppressor
    }

    [CreateAssetMenu(fileName = "Weapon_", menuName = "--->MG_Hex/MG_WeaponSO", order = 52)]
    public class WeaponSO : ScriptableObject
    {
        public Sprite icon;

        [Header("Identity")]
        public string id;
        private string weaponName;
        [TextArea] public string description;
        public WeaponType weaponType;

        [Header("Attachments")]
        public SightType sight = SightType.IronSights;
        public MuzzleType muzzle = MuzzleType.None;

        [Header("Damage Profile")]
        public int antiInfantryDamage = 0;
        public int antiVehicleDamage = 0;
        public int antiAirLowDamage = 0;
        public int antiAirHighDamage = 0;

        [Tooltip("Сколько гексов вокруг точки поражения получает урон. 0 = только цель.")]
        [Range(0, 5)] public int splashRadiusHexes = 0;

        [Header("Accuracy & Targeting")]
        [Range(0f, 1f)] public float baseAccuracy = 0.75f;
        [Tooltip("Штраф или бонус на дальности. 1 = нейтрально.")]
        public float rangeAccuracyFactor = 1f;
        [Tooltip("Сколько ходов нужно потратить на прицеливание перед первым выстрелом.")]
        public int aimTurnsRequired = 0;
        [Tooltip("Сброс прицеливания, если цель ушла из зоны видимости.")]
        public bool loseAimOnTargetLost = true;

        [Header("Ammo & Economy")]
        [Tooltip("-1 = бесконечно, иначе локальный магазин (например у миномета).")]
        public int localAmmoCapacity = -1;
        [Tooltip("Сколько выстрелов делает оружие за один ход.")]
        public int shotsPerRound = 1;
        [Tooltip("Сколько глобального Ammo тратит один выстрел.")]
        public int globalAmmoCostPerShot = 1;

        [Header("Fire Control")]
        [Tooltip("Можно ли стрелять в другую цель, чем остальное оружие юнита.")]
        public bool independentTargeting = false;
        [Tooltip("Можно ли стрелять после движения.")]
        public bool canFireAfterMove = true;
        [Tooltip("Перезарядка (ходов), прежде чем снова можно стрелять).")]
        public int cooldownTurns = 0;

        public string WeaponName { get => weaponName;  }
    }
}
