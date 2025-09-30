using character_creation_system.Warrior_Section;
using ConsoleTableExt;

public class WarriorCharachter : CharacterCreation
{

    public override ICombatant GetCombatantCharacter()
    {
        return new WarriorCombatant();
    }
    public override void DisplayCharacterInfo()
    {
        ICombatant CharchterResult = GetCombatantCharacter();

        ConsoleTableBuilder.From(WarriorColliction(CharchterResult))
            .AddColumn("combatants", "Skilks")
    .WithTitle("Warrior", ConsoleColor.Black, ConsoleColor.White)
    .WithFormat(ConsoleTableBuilderFormat.Alternative)
    .ExportAndWriteLine();
    }

    public List<List<string>> WarriorColliction(ICombatant combatant)
    {
        return new List<List<string>>()
        {
         new List<string>() { combatant.Weapon() ,combatant.CombatSkills() },
         new List<string>() { combatant.Shiled() ,combatant.DefensiveSkills() },
         new List<string>() { combatant.Arrmor() ,combatant.SpecialSkills() },
        };
    }
}











