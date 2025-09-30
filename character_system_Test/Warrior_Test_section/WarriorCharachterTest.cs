using character_creation_system.Warrior_Section;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace character_system_Test.Warrior_Test_section;

public class WarriorCharachterTest
{

    [Fact]

    public void GetCombatantCharacter_ShouldReturnWarriorCombatantType()
    {
        // Arrange
        var warriorCharacter = new WarriorCharachter();
        // Act
        var combatant = warriorCharacter.GetCombatantCharacter();
        // Assert
        combatant.Should().BeOfType<WarriorCombatant>();
    }


    [Theory]
    [MemberData(nameof(WarriorCollictionData))]
    public void WarriorColliction_shouldBeTheSameAsExpected(List<List<string>> expected)
    {
        // Arrange
        var warriorCharacter = new WarriorCharachter();
        var combatant = warriorCharacter.GetCombatantCharacter();

        // Act
        var result = warriorCharacter.WarriorColliction(combatant);
        var trimmedExpected = expected.Select(list => list.Select(item => item.Trim()).ToList()).ToList();
        var trimmedResult = result.Select(list => list.Select(item => item.Trim()).ToList()).ToList();

        // Assert
        trimmedResult.Should().BeEquivalentTo(trimmedExpected);
        trimmedResult.Should().HaveCount(expected.Count);
    }


    public static IEnumerable<object[]> WarriorCollictionData()
    {
        return new List<object[]>
    {
        new object[]
        {
            new List<List<string>>
            {
                new List<string> { "Sword(high physical damage)", "Berserker Rage (increases attack power)" },
                new List<string> { "  Tower Shield(additional protection)", "Shield Block (reduces incoming damage)" },
                new List<string> { "Heavy Plate Armor(maximum defense)", "Charge Attack (high damage single strike)" }
            }
        }
    };
    }


}
