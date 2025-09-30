using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace character_system_Test.Archer_Test_section;

using Xunit;
using FluentAssertions;

public class ArcherCombatantTests
{
    private readonly ArcherCombatant _archer;

    public ArcherCombatantTests()
    {
        _archer = new ArcherCombatant();
    }

    [Fact]
    public void Weapon_ShouldReturnLongbow()
    {
        // Act
        var result = _archer.Weapon();

        // Assert
        result.Should().Be("Longbow (ranged physical damage)");
    }

    [Fact]
    public void Armor_ShouldReturnLeatherArmor()
    {
        // Act
        var result = _archer.Arrmor();

        // Assert
        result.Should().Be("Leather Armor (medium defense, high mobility)");
    }

    [Fact]
    public void Shield_ShouldReturnQuiver()
    {
        // Act
        var result = _archer.Shiled();

        // Assert
        result.Should().Be("Quiver (increased ammunition)");
    }

    [Fact]
    public void CombatSkills_ShouldReturnPrecisionShot()
    {
        // Act
        var result = _archer.CombatSkills();

        // Assert
        result.Should().Be("Precision Shot (critical hit chance)");
    }

    [Fact]
    public void DefensiveSkills_ShouldReturnDodgeRoll()
    {
        // Act
        var result = _archer.DefensiveSkills();

        // Assert
        result.Should().Be("Dodge Roll (evasion boost)");
    }

    [Fact]
    public void SpecialSkills_ShouldReturnMultiShot()
    {
        // Act
        var result = _archer.SpecialSkills();

        // Assert
        result.Should().Be("Multi-Shot (hits multiple targets)");
    }

    [Fact]
    public void ArcherCombatant_ShouldImplementICombatant()
    {
        // Assert
        _archer.Should().BeAssignableTo<ICombatant>();
    }

    [Fact]
    public void AllMethods_ShouldReturnNonEmptyStrings()
    {
        // Act & Assert
        _archer.Weapon().Should().NotBeNullOrEmpty();
        _archer.Arrmor().Should().NotBeNullOrEmpty();
        _archer.Shiled().Should().NotBeNullOrEmpty();
        _archer.CombatSkills().Should().NotBeNullOrEmpty();
        _archer.DefensiveSkills().Should().NotBeNullOrEmpty();
        _archer.SpecialSkills().Should().NotBeNullOrEmpty();
    }
}