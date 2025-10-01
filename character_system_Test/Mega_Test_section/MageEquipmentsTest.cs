using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace character_system_Test.Mega_Test_section;

public class MageCombatantTests
{
    private readonly MageCombatant _mage;

    public MageCombatantTests()
    {
        _mage = new MageCombatant();
    }

    [Fact]
    public void Weapon_ShouldReturnMagicStaff()
    {
        // Act
        var result = _mage.Weapon();

        // Assert
        result.Should().Be("Magic Staff - Amplifies spell damage and channels arcane energy for powerful magical attacks");
    }

    [Fact]
    public void Armor_ShouldReturnMysticRobes()
    {
        // Act
        var result = _mage.Armor();

        // Assert
        result.Should().Be("Mystic Robes - Provides light defense with enhanced magic resistance to protect against enemy spells");
    }

    [Fact]
    public void Shield_ShouldReturnSpellFocusOrb()
    {
        // Act
        var result = _mage.Shield();

        // Assert
        result.Should().Be("Spell Focus Orb - Enhances mana reserves and improves spell casting efficiency");
    }

    [Fact]
    public void CombatSkills_ShouldReturnFireball()
    {
        // Act
        var result = _mage.CombatSkills();

        // Assert
        result.Should().Be("Fireball - Unleashes a blazing sphere of fire that explodes on impact, dealing area damage to multiple enemies");
    }

    [Fact]
    public void DefensiveSkills_ShouldReturnMagicShield()
    {
        // Act
        var result = _mage.DefensiveSkills();

        // Assert
        result.Should().Be("Magic Shield - Conjures a protective barrier of pure magical energy that absorbs incoming damage");
    }

    [Fact]
    public void SpecialSkills_ShouldReturnTeleport()
    {
        // Act
        var result = _mage.SpecialSkills();

        // Assert
        result.Should().Be("Teleport - Instantly transports the mage across short distances, allowing quick repositioning in combat");
    }

    [Fact]
    public void MageCombatant_ShouldImplementICombatant()
    {
        // Assert
        _mage.Should().BeAssignableTo<ICombatant>();
    }

    [Fact]
    public void AllMethods_ShouldReturnNonEmptyStrings()
    {
        // Act & Assert
        _mage.Weapon().Should().NotBeNullOrEmpty();
        _mage.Armor().Should().NotBeNullOrEmpty();
        _mage.Shield().Should().NotBeNullOrEmpty();
        _mage.CombatSkills().Should().NotBeNullOrEmpty();
        _mage.DefensiveSkills().Should().NotBeNullOrEmpty();
        _mage.SpecialSkills().Should().NotBeNullOrEmpty();
    }

    /*Addtion Test Case*/
    [Fact]
    public void Weapon_ShouldContainMagicStaff()
    {
        // Act
        var result = _mage.Weapon();

        // Assert
        result.Should().Contain("Magic Staff");
    }

    [Fact]
    public void Armor_ShouldContainMysticRobes()
    {
        // Act
        var result = _mage.Armor();

        // Assert
        result.Should().Contain("Mystic Robes");
    }

    [Fact]
    public void Shield_ShouldStartWithSpellFocusOrb()
    {
        // Act
        var result = _mage.Shield();

        // Assert
        result.Should().StartWith("Spell Focus Orb");
    }

    [Fact]
    public void CombatSkills_ShouldContainFireball()
    {
        // Act
        var result = _mage.CombatSkills();

        // Assert
        result.Should().Contain("Fireball")
            .And.Contain("area damage");
    }

    [Fact]
    public void DefensiveSkills_ShouldContainMagicShield()
    {
        // Act
        var result = _mage.DefensiveSkills();

        // Assert
        result.Should().Contain("Magic Shield")
            .And.Contain("magical energy");
    }

    [Fact]
    public void SpecialSkills_ShouldContainTeleport()
    {
        // Act
        var result = _mage.SpecialSkills();

        // Assert
        result.Should().Contain("Teleport")
            .And.Contain("repositioning");
    }

}
