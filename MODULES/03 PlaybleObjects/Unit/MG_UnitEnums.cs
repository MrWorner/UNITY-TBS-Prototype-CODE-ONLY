using System;

public enum UnitCategory
{
    Infantry,
    Support,
    Vehicle,
    Artillery,
    Air,
    Naval,
    Command
}

public enum UnitRole
{
    General,      // Обычная роль
    Assault,      // Штурм
    Defense,      // Оборона
    Recon,        // Разведка
    Elite,        // Элитные силы
    Specialist,   // Специалисты
    Support,    // Поддержка / инженеры
    Strike,       // Ударная мощь (артиллерия, авиация)
    AntiAir,       // ПВО
    Command       // Штаб / юнит командования
}

[AttributeUsage(AttributeTargets.Field)]
public class UnitInfoAttribute : Attribute
{
    public UnitCategory Category { get; }
    public UnitRole Role { get; }

    public UnitInfoAttribute(UnitCategory category, UnitRole role)
    {
        Category = category;
        Role = role;
    }
}

public enum UnitType
{
    // ========== INFANTRY ==========
    [UnitInfo(UnitCategory.Infantry, UnitRole.Defense)]
    Militia,

    [UnitInfo(UnitCategory.Infantry, UnitRole.General)]
    RegularInfantry,

    [UnitInfo(UnitCategory.Infantry, UnitRole.Assault)]
    ShockInfantry,

    [UnitInfo(UnitCategory.Infantry, UnitRole.Elite)]
    SpecialForces,

    [UnitInfo(UnitCategory.Infantry, UnitRole.Recon)]
    MountainInfantry,

    // ========== SUPPORT ==========
    [UnitInfo(UnitCategory.Support, UnitRole.Support)]
    CombatEngineers,

    [UnitInfo(UnitCategory.Support, UnitRole.Specialist)]
    NBCTroops,

    [UnitInfo(UnitCategory.Support, UnitRole.Specialist)]
    SniperTeam,

    [UnitInfo(UnitCategory.Support, UnitRole.Specialist)]
    MGTeam,

    [UnitInfo(UnitCategory.Support, UnitRole.Specialist)]
    ATTeam,

    [UnitInfo(UnitCategory.Support, UnitRole.AntiAir)]
    MANPADSTeam,

    [UnitInfo(UnitCategory.Support, UnitRole.Specialist)]
    MortarTeam,

    [UnitInfo(UnitCategory.Support, UnitRole.Recon)]
    ReconTeam,

    [UnitInfo(UnitCategory.Infantry, UnitRole.Support)]
    Medics,

    [UnitInfo(UnitCategory.Infantry, UnitRole.Specialist)]
    Flamethrowers,

    // ========== VEHICLES ==========
    [UnitInfo(UnitCategory.Vehicle, UnitRole.Recon)]
    LightVehicle,

    [UnitInfo(UnitCategory.Vehicle, UnitRole.General)]
    APC,

    [UnitInfo(UnitCategory.Vehicle, UnitRole.General)]
    IFV,

    [UnitInfo(UnitCategory.Vehicle, UnitRole.Strike)]
    Tank,

    [UnitInfo(UnitCategory.Vehicle, UnitRole.Strike)]
    HeavyIFV,

    [UnitInfo(UnitCategory.Vehicle, UnitRole.Strike)]
    WheeledTankDestroyer,

    [UnitInfo(UnitCategory.Vehicle, UnitRole.Strike)]
    Walkers,

    // ========== ARTILLERY ==========
    [UnitInfo(UnitCategory.Artillery, UnitRole.Strike)]
    Artillery,

    [UnitInfo(UnitCategory.Artillery, UnitRole.AntiAir)]
    AAUnit,

    [UnitInfo(UnitCategory.Artillery, UnitRole.Strike)]
    RocketArtillery,

    // ========== AIR ==========
    [UnitInfo(UnitCategory.Air, UnitRole.Recon)]
    Helicopter,

    [UnitInfo(UnitCategory.Air, UnitRole.Strike)]
    Fighter,

    [UnitInfo(UnitCategory.Air, UnitRole.Strike)]
    Bomber,

    [UnitInfo(UnitCategory.Air, UnitRole.Recon)]
    UAV,

    // ========== NAVAL ==========
    [UnitInfo(UnitCategory.Naval, UnitRole.Recon)]
    PatrolBoat,

    [UnitInfo(UnitCategory.Naval, UnitRole.General)]
    Frigate,

    [UnitInfo(UnitCategory.Naval, UnitRole.Strike)]
    Submarine,

    [UnitInfo(UnitCategory.Naval, UnitRole.Strike)]
    Carrier
}