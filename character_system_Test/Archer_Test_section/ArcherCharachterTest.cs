using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace character_system_Test.Archer_Test_section;

public class ArcherCharachterTest
{

    [Fact]
    public void GetCombatantCharacter_shouldReturnArchertype()
    {
        /*arrange*/
        var CombatantCharacter = new ArcherCharachter().GetCombatantCharacter();
        /*Act*/
        CombatantCharacter.Should().NotBeNull();
        CombatantCharacter.Should().BeOfType<ArcherCombatant>();

    }


    [Theory]
    [MemberData(nameof(ArcherCollictioExcpected))]
    public void ArcherColliction_ShouldBeAsExcpected(List<List<string>> Excpected)
    {
        // Arrange
        var warriorCharacter = new ArcherCharachter();
        var combatant = warriorCharacter.GetCombatantCharacter();

        // Act
        var result = warriorCharacter.ArcherColliction(combatant);
        var trimmedExpected = Excpected.Select(list => list.Select(item => item.Trim()).ToList()).ToList();
        var trimmedResult = result.Select(list => list.Select(item => item.Trim()).ToList()).ToList();

        // Assert
        trimmedResult.Should().BeEquivalentTo(trimmedExpected);
        trimmedResult.Should().HaveCount(Excpected.Count);
    }

    public static IEnumerable<object[]> ArcherCollictioExcpected()
    {
        return new List<object[]>
        {
            new object[]
            {
                new List<List<string>>
                {
                       new List<string>() { "Longbow (ranged physical damage)", "Precision Shot (critical hit chance)" },
        new List<string>() { "Quiver (increased ammunition)", "Dodge Roll (evasion boost)" },
        new List<string>() { "Leather Armor (medium defense, high mobility)", "Multi-Shot (hits multiple targets)" }
                }

            }
        };

    }
}
