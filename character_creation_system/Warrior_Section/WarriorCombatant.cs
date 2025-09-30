namespace character_creation_system.Warrior_Section;

public class WarriorCombatant : ICombatant
{
    public string Arrmor() => "Heavy Plate Armor(maximum defense)";

    public string CombatSkills() => "Berserker Rage (increases attack power)";

    public string DefensiveSkills() => "Shield Block (reduces incoming damage)";

    public string Shiled() => "Tower Shield(additional protection)";

    public string SpecialSkills() => "Charge Attack (high damage single strike)";

    public string Weapon() => "Sword(high physical damage)";
}