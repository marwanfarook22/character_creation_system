

using static System.Net.Mime.MediaTypeNames;

Console.ReadKey();

public abstract class CharchterCreation
{
    public abstract ICombatant GetCombatantCharacter();

    //public abstract void SetCharchter();
}

public class WarriorCharachter : CharchterCreation
{
    public override ICombatant GetCombatantCharacter()
    {
        return new WarriorCombatant();
    }
}






public interface ICharacterSkills
{
    public string CombatSkills();
    public string DefensiveSkills();
    public string SpecialSkills();

}
public interface ICombatant : ICharacterSkills
{
    public string Weapon();
    public string Arrmor();
    public string Shiled();
}



public class WarriorCombatant : ICombatant
{
    public string Arrmor() => "Heavy Plate Armor(maximum defense)";

    public string CombatSkills() => " Berserker Rage (increases attack power)";

    public string DefensiveSkills() => "Shield Block (reduces incoming damage)";

    public string Shiled() => "Tower Shield(additional protection)";

    public string SpecialSkills() => "Charge Attack (high damage single strike)";

    public string Weapon() => "Sword(high physical damage)";
}

public class ArcherEquipemnts
{

}
public class MageEqupimnets
{

}











