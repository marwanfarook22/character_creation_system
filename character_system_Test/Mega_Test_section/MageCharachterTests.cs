using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace character_system_Test.Mega_Test_section;

public class MageCharachterTests
{
    [Fact]
    public void GetCombatantCharacter_ShouldBeTypeMageCombatant()
    {
        /*Arrange*/
        var character = new MageCharachter().GetCombatantCharacter();
        /*Act*/
        character.Should().BeOfType<MageCombatant>();
    }

    [Theory]
    [MemberData(nameof(ArcherCollictioExcpected))]

    public void MageColliction_shouldBeAsExcpected(List<List<string>> Excpected)
    {

        /*Arrange*/
        var _mage = new MageCharachter();
        var MageColliction = new MageCharachter().MageColliction(_mage.GetCombatantCharacter());

        /*Act*/
        var EditeableExcpected = Excpected.Select(x => x.Select(y => y.ToString().Trim()).ToList()).ToList();
        var EditeableMageColliction = MageColliction.Select(list => list.Select(item => item.Trim()).ToList()).ToList();
        /*Arrange*/

        EditeableExcpected.Should().BeEquivalentTo(EditeableMageColliction);
        EditeableExcpected.Should().HaveCount(EditeableMageColliction.Count);

    }



    public static IEnumerable<object[]> ArcherCollictioExcpected()
    {
        return new List<object[]>
    {
        new object[]
        {
            new List<List<string>>
            {
                new List<string>()
                {
                    "Magic Staff - Amplifies spell damage and channels arcane energy for powerful magical attacks",
                    "Fireball - Unleashes a blazing sphere of fire that explodes on impact, dealing area damage to multiple enemies"
                },
                new List<string>()
                {
                    "Spell Focus Orb - Enhances mana reserves and improves spell casting efficiency",
                    "Magic Shield - Conjures a protective barrier of pure magical energy that absorbs incoming damage"
                },
                new List<string>()
                {
                    "Mystic Robes - Provides light defense with enhanced magic resistance to protect against enemy spells",
                    "Teleport - Instantly transports the mage across short distances, allowing quick repositioning in combat"
                }
            }
        }
    };
    }

}
