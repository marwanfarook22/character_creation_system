using character_creation_system.Warrior_Section;
using FluentAssertions;
using Xunit;

public class WarriorCombatantTests
{
    private readonly WarriorCombatant _warrior;

    public WarriorCombatantTests()
    {
        _warrior = new WarriorCombatant();
    }

    [Fact]
    public void Armor_ShouldReturnHeavyPlateArmor()
    {
        // Act
        var result = _warrior.Arrmor();

        // Assert
        result.Should().Be("Heavy Plate Armor(maximum defense)");
    }

    [Fact]
    public void CombatSkills_ShouldReturnBerserkerRage()
    {
        // Act
        var result = _warrior.CombatSkills();

        // Assert
        result.Should().Be("Berserker Rage (increases attack power)");
    }

    [Fact]
    public void DefensiveSkills_ShouldReturnShieldBlock()
    {
        // Act
        var result = _warrior.DefensiveSkills();

        // Assert
        result.Should().Be("Shield Block (reduces incoming damage)");
    }

    [Fact]
    public void Shield_ShouldReturnTowerShield()
    {
        // Act
        var result = _warrior.Shiled();

        // Assert
        result.Should().Be("Tower Shield(additional protection)");
    }

    [Fact]
    public void SpecialSkills_ShouldReturnChargeAttack()
    {
        // Act
        var result = _warrior.SpecialSkills();

        // Assert
        result.Should().Be("Charge Attack (high damage single strike)");
    }


    [Fact]
    public void Weapon_ShouldReturnSword()
    {
        // Act
        var result = _warrior.Weapon();

        // Assert
        result.Should().Be("Sword(high physical damage)");
    }

    [Fact]
    public void WarriorCombatant_ShouldImplementICombatant()
    {
        // Assert
        _warrior.Should().BeAssignableTo<ICombatant>();
    }
    [Fact]
    public void AllMethods_ShouldReturnNonEmptyStrings()
    {
        // Act & Assert
        _warrior.Arrmor().Should().NotBeNullOrEmpty();
        _warrior.CombatSkills().Should().NotBeNullOrEmpty();
        _warrior.DefensiveSkills().Should().NotBeNullOrEmpty();
        _warrior.Shiled().Should().NotBeNullOrEmpty();
        _warrior.SpecialSkills().Should().NotBeNullOrEmpty();
        _warrior.Weapon().Should().NotBeNullOrEmpty();
    }
}