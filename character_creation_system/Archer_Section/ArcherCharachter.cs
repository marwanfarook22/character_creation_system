
using ConsoleTableExt;

public class ArcherCharachter : CharacterCreation
{
    public override void DisplayCharacterInfo()
    {
        ICombatant CharchterResult = GetCombatantCharacter();

        ConsoleTableBuilder.From(ArcherColliction(CharchterResult))
            .AddColumn("combatants", "Skilks")
    .WithTitle("Warrior", ConsoleColor.Black, ConsoleColor.White)
    .WithFormat(ConsoleTableBuilderFormat.Alternative)
    .ExportAndWriteLine();
    }

    public List<List<string>> ArcherColliction(ICombatant archer)
    {
        return new List<List<string>>()
    {
        new List<string>() { archer.Weapon(), archer.CombatSkills() },
        new List<string>() { archer.Shiled(), archer.DefensiveSkills() },
        new List<string>() { archer.Arrmor(), archer.SpecialSkills() }
    };


    }

    public override ICombatant GetCombatantCharacter()
    {
        return new ArcherCombatant();
    }
}











