

using ConsoleTableExt;

public class MageCharachter : CharacterCreation
{
    public override void DisplayCharacterInfo()
    {
        ICombatant CharchterResult = GetCombatantCharacter();
        ConsoleTableBuilder.From(MageColliction(CharchterResult))
            .AddColumn("combatants", "Skilks")
            .WithTitle("Mega", ConsoleColor.Black, ConsoleColor.White)
    .WithFormat(ConsoleTableBuilderFormat.Alternative)
    .ExportAndWriteLine();

    }

    public List<List<string>> MageColliction(ICombatant charchterResult)
    {
        return new List<List<string>>()
        {
            new List<string>() { charchterResult.Weapon(), charchterResult.CombatSkills() },
            new List<string>() { charchterResult.Shield(), charchterResult.DefensiveSkills() },
            new List<string>() { charchterResult.Armor(), charchterResult.SpecialSkills() }



        };
    }

    public override ICombatant GetCombatantCharacter()
    {
        return new MageCombatant();
    }
}











