# RPG Character Creation System

A flexible and extensible character creation system for RPG games, demonstrating the Abstract Factory design pattern with complete equipment and ability sets for different character classes.

## 🎮 Overview

This project implements a character creation system where players can create different character classes (Warrior, Mage, Archer), each with unique equipment sets and abilities. The system uses the Abstract Factory pattern to ensure each character type receives appropriate and compatible equipment and skills.

## 📑 Table of Contents

- [Features](#-features)
- [Architecture](#-architecture)
- [Technologies & Libraries](#-technologies--libraries)
- [Character Details](#-character-details)
  - [Warrior](#-warrior)
  - [Mage](#-mage)
  - [Archer](#-archer)
- [Getting Started](#-getting-started)
  - [Prerequisites](#prerequisites)
  - [Installation](#installation)
- [Testing](#-testing)
- [Usage Example](#-usage-example)
- [Learning Objectives](#-learning-objectives)
- [Contributing](#-contributing)
- [License](#-license)
- [Acknowledgments](#-acknowledgments)

## ✨ Features

- **Three Distinct Character Classes**
  - Warrior: Heavy armor, melee combat specialist
  - Mage: Magical prowess with spell-based abilities
  - Archer: Ranged combat with high mobility

- **Complete Equipment System**
  - Class-specific weapons, armor, and accessories
  - Balanced stats for each equipment type

- **Unique Ability Sets**
  - Offensive, defensive, and special abilities per class
  - Class-appropriate skill combinations

- **Interactive Character Selection**
  - Console-based character selection menu
  - Clean and intuitive user interface

- **Clean Console Display**
  - Character details displayed in formatted tables using `ConsoleTableExt`

## 🏗️ Architecture

### Design Pattern: Abstract Factory

The project implements the Abstract Factory pattern to create families of related objects (equipment and abilities) without specifying their concrete classes.

```
ICharacterFactory (Abstract Factory)
├── WarriorFactory
├── MageFactory
└── ArcherFactory
```

Each factory produces:
- Equipment (Weapon, Armor, Accessory/Shield)
- Abilities (Offensive, Defensive, Special)

## 🛠️ Technologies & Libraries

- **.NET** - Core framework
- **NUnit** - Unit testing framework
- **FluentAssertions** - Expressive assertion library for tests
- **ConsoleTableExt** - Beautiful console table formatting

## 📋 Character Details

### ⚔️ Warrior
**Equipment:**
- Weapon: Sword (high physical damage)
- Armor: Heavy Plate Armor (maximum defense)
- Shield: Tower Shield (additional protection)

**Abilities:**
- Combat Skill: Berserker Rage (increases attack power)
- Defensive Skill: Shield Block (reduces incoming damage)
- Special: Charge Attack (high damage single strike)

### 🔮 Mage
**Equipment:**
- Weapon: Magic Staff (spell damage amplification)
- Armor: Mystic Robes (light defense, magic resistance)
- Accessory: Spell Focus Orb (mana enhancement)

**Abilities:**
- Offensive Spell: Fireball (area damage)
- Defensive Spell: Magic Shield (magical protection)
- Utility: Teleport (mobility spell)

### 🏹 Archer
**Equipment:**
- Weapon: Longbow (ranged physical damage)
- Armor: Leather Armor (medium defense, high mobility)
- Accessory: Quiver (increased ammunition)

**Abilities:**
- Ranged Skill: Precision Shot (critical hit chance)
- Mobility Skill: Dodge Roll (evasion boost)
- Special: Multi-Shot (hits multiple targets)

## 🚀 Getting Started

### Prerequisites

- .NET SDK (version 6.0 or higher recommended)
- IDE (Visual Studio, VS Code, or Rider)

### Installation

1. Clone the repository
```bash
git clone https://github.com/yourusername/rpg-character-creation.git
cd rpg-character-creation
```

2. Restore dependencies
```bash
dotnet restore
```

3. Build the project
```bash
dotnet build
```

4. Run the application
```bash
dotnet run
```

## 🧪 Testing

The project includes comprehensive unit tests using NUnit and FluentAssertions.

Run all tests:
```bash
dotnet test
```

Run tests with detailed output:
```bash
dotnet test --verbosity normal
```

### Test Coverage

- Factory pattern implementation validation
- Equipment creation for each character class
- Ability creation and assignment
- Character initialization and setup

## 💡 Usage Example

When you run the application, you'll be greeted with an interactive menu:

```
=== Choose Your Main Character ===
  [0] Warrior
  [1] Mage
  [2] Archer
==================================
Enter your choice (0-2):
```

Simply enter the number corresponding to your desired character class, and the system will create and display your character with all equipment and abilities in a formatted table.

## 🎯 Learning Objectives

This project demonstrates:
- ✅ Abstract Factory design pattern implementation
- ✅ SOLID principles (especially Open/Closed and Dependency Inversion)
- ✅ Unit testing with NUnit and FluentAssertions
- ✅ Clean code organization and separation of concerns
- ✅ Console application development with formatted output
- ✅ User input handling and validation

## 🤝 Contributing

Contributions are welcome! Feel free to:
- Add new character classes
- Implement additional equipment types
- Expand the ability system
- Improve test coverage
- Enhance the display formatting

## 📝 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🙏 Acknowledgments

- NUnit Team for the testing framework
- FluentAssertions for expressive test assertions
- ConsoleTableExt for beautiful table formatting
- The community for design pattern guidance

---

**Happy Character Creating! 🎮⚔️🔮🏹**
