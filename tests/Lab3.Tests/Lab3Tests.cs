using Itmo.ObjectOrientedProgramming.Lab3.Core.Abilities;
using Itmo.ObjectOrientedProgramming.Lab3.Core.Catalogs;
using Itmo.ObjectOrientedProgramming.Lab3.Core.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Core.Factories;
using Itmo.ObjectOrientedProgramming.Lab3.Core.Modifiers;
using Itmo.ObjectOrientedProgramming.Lab3.Core.Spell;
using Itmo.ObjectOrientedProgramming.Lab3.Game.Battles;
using Itmo.ObjectOrientedProgramming.Lab3.Game.Board;
using Itmo.ObjectOrientedProgramming.Lab3.Services;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class Lab3Tests
{
    public class CreatureCoreTests
    {
        [Fact]
        public void Constructor_ShouldInitializeCorrectly()
        {
            var creature = new BattleCreature(damage: 5, health: 10);

            Assert.Equal(5, creature.Damage);
            Assert.Equal(10, creature.Health);
            Assert.True(creature.IsAlive);
        }

        [Fact]
        public void TakeDamage_ShouldReduceHealth()
        {
            var creature = new BattleCreature(5, 10);

            creature.TakeDamage(3);

            Assert.Equal(7, creature.Health);
            Assert.True(creature.IsAlive);
        }

        [Fact]
        public void TakeDamage_ShouldKillCreature()
        {
            var creature = new BattleCreature(5, 10);

            creature.TakeDamage(15);

            Assert.Equal(0, creature.Health);
            Assert.False(creature.IsAlive);
        }

        [Fact]
        public void TakeDamage_ShouldNotGoBelowZeroHealth()
        {
            var creature = new BattleCreature(damage: 3, health: 5);

            creature.TakeDamage(100);

            Assert.Equal(0, creature.Health);
            Assert.False(creature.IsAlive);
        }

        [Fact]
        public void Attack_ShouldDamageTarget()
        {
            var attacker = new BattleCreature(5, 10);
            var target = new BattleCreature(3, 8);

            attacker.Attack(target);

            Assert.Equal(3, target.Health);
        }

        [Fact]
        public void Attack_WhenAttackerIsDead()
        {
            var attacker = new BattleCreature(5, 0);
            var target = new BattleCreature(3, 8);

            attacker.Attack(target);

            Assert.Equal(8, target.Health);
        }

        [Fact]
        public void Attack_ShouldNotReduceHealth_WhenTargetAlreadyDead()
        {
            var attacker = new BattleCreature(damage: 5, health: 5);
            var target = new BattleCreature(damage: 1, health: 3);

            // Kill target first
            attacker.Attack(target);
            Assert.False(target.IsAlive);
            int healthAfterDeath = target.Health;

            attacker.Attack(target); // attack corpse

            Assert.Equal(healthAfterDeath, target.Health);
            Assert.False(target.IsAlive);
        }

        [Fact]
        public void Clone_ShouldCreateIndependentCopy()
        {
            var original = new BattleCreature(5, 10);

            ICreature clone = original.Clone();
            clone.TakeDamage(5);

            Assert.Equal(10, original.Health);
            Assert.Equal(5, clone.Health);
        }

        [Fact]
        public void Clone_WhenOriginalTakesDamageAfterClone()
        {
            var original = new BattleCreature(damage: 4, health: 10);

            ICreature copy = original.Clone();
            original.TakeDamage(6);

            Assert.Equal(10, copy.Health);
            Assert.Equal(4, copy.Damage);
            Assert.Equal(4, original.Health);
        }
    }

    public class ModifierTests
    {
        [Fact]
        public void MagicShield_ShouldBlockFirstDamage()
        {
            var creature = new BattleCreature(5, 10);
            ICreature shielded = new MagicShieldModifier().Apply(creature);

            shielded.TakeDamage(9999);

            Assert.Equal(10, shielded.Health);
            Assert.True(shielded.IsAlive);
        }

        [Fact]
        public void MagicShield_ShouldNotBlockSecondDamage()
        {
            var creature = new BattleCreature(5, 10);
            ICreature shielded = new MagicShieldModifier().Apply(creature);

            shielded.TakeDamage(3);
            shielded.TakeDamage(4);

            Assert.Equal(6, shielded.Health);
        }

        [Fact]
        public void MagicShield_ShouldIgnoreZeroDamage()
        {
            var creature = new BattleCreature(5, 10);
            ICreature shielded = new MagicShieldModifier().Apply(creature);

            shielded.TakeDamage(0);
            shielded.TakeDamage(5);

            Assert.Equal(10, shielded.Health); // Shield still active
        }

        [Fact]
        public void MagicShield_Clone_ShouldPreserveState()
        {
            var creature = new BattleCreature(5, 10);
            ICreature shielded = new MagicShieldModifier().Apply(creature);
            shielded.TakeDamage(3); // Shield used

            ICreature clone = shielded.Clone();
            clone.TakeDamage(2);

            Assert.Equal(10, shielded.Health);
            Assert.Equal(8, clone.Health); // Clone takes damage (shield was used)
        }

        [Fact]
        public void DoubleAttack_ShouldAttackTwice()
        {
            var attacker = new BattleCreature(3, 10);
            ICreature modified = new DoubleAttackModifier().Apply(attacker);
            var target = new BattleCreature(2, 10);

            modified.Attack(target);

            Assert.Equal(4, target.Health); // 10 - 3 - 3
        }

        [Fact]
        public void DoubleAttack_WhenAttackerIsAlreadyDead()
        {
            var attacker = new BattleCreature(3, 0);
            ICreature modified = new DoubleAttackModifier().Apply(attacker);
            var target = new BattleCreature(2, 10);

            modified.Attack(target);

            Assert.Equal(10, target.Health);
            Assert.True(target.IsAlive);
        }

        [Fact]
        public void DoubleAttack_WhenCreatureHasZeroDamage()
        {
            var attacker = new BattleCreature(0, 10);
            ICreature modified = new DoubleAttackModifier().Apply(attacker);
            var target = new BattleCreature(2, 10);

            modified.Attack(target);

            Assert.Equal(10, target.Health);
        }

        [Fact]
        public void AnalystAbility_ShouldIncreaseAttackBeforeEachAttack()
        {
            var creature = new BattleCreature(2, 10);
            ICreature analyst = new AnalystAbility().Apply(creature);
            var target = new BattleCreature(1, 20);

            int initialDamage = analyst.Damage;
            analyst.Attack(target);
            int damageAfterFirstAttack = analyst.Damage;
            analyst.Attack(target);
            int damageAfterSecondAttack = analyst.Damage;

            Assert.Equal(2, initialDamage);
            Assert.Equal(4, damageAfterFirstAttack); // 2 + 2
            Assert.Equal(6, damageAfterSecondAttack); // 4 + 2
            Assert.Equal(10, target.Health); // 20 - 4 - 6
        }

        [Fact]
        public void LastStand_WhenReceivingNonLethalDamage()
        {
            var creature = new BattleCreature(3, 10);
            ICreature fighter = new LastStandAbility().Apply(creature);
            var target = new BattleCreature(1, 10);

            // Trigger LastStand (non-lethal)
            fighter.TakeDamage(5);

            Assert.Equal(5, fighter.Health);
            Assert.Equal(6, fighter.Damage); // 3 * 2

            fighter.Attack(target);
            Assert.Equal(4, target.Health); // 10 - 6
            Assert.Equal(6, fighter.Damage);

            target.Attack(fighter);
            Assert.True(fighter.IsAlive);
            Assert.Equal(12, fighter.Damage); // 6 * 2

            // Another attack finishes the target, damage still doubled until combat end
            fighter.Attack(target);
            Assert.Equal(0, target.Health);
            Assert.False(target.IsAlive);
            Assert.Equal(12, fighter.Damage);
        }

        [Fact]
        public void LastStand_WhenReceivingLethalDamage()
        {
            var creature = new BattleCreature(3, 10);
            ICreature fighter = new LastStandAbility().Apply(creature);

            fighter.TakeDamage(15);

            Assert.Equal(0, fighter.Health);
            Assert.Equal(3, fighter.Damage);
        }

        [Fact]
        public void LastStand_NotTriggeredWhenShieldBlocks()
        {
            ICreature fighter = new BattleCreature(2, 5);
            fighter = new LastStandAbility().Apply(fighter);
            fighter = new MagicShieldModifier().Apply(fighter);

            fighter.TakeDamage(5);
            Assert.Equal(2, fighter.Damage);
            Assert.Equal(5, fighter.Health);

            fighter.TakeDamage(1);
            Assert.Equal(4, fighter.Damage);
            Assert.Equal(4, fighter.Health);
        }

        [Fact]
        public void Doppelganger_ShouldCopyHigherStats()
        {
            var doppel = new BattleCreature(1, 1);
            ICreature mimic = new DoppelgangerAbility().Apply(doppel);
            var target = new BattleCreature(5, 10);

            mimic.Attack(target);

            // Assert
            Assert.Equal(5, mimic.Damage);
            Assert.Equal(10, mimic.Health);
        }

        [Fact]
        public void Doppelganger_WhenTargetIsWeaker()
        {
            var doppel = new BattleCreature(8, 12);
            ICreature mimic = new DoppelgangerAbility().Apply(doppel);
            var target = new BattleCreature(3, 5);

            mimic.Attack(target);

            Assert.Equal(8, mimic.Damage);
            Assert.Equal(12, mimic.Health);
        }

        [Fact]
        public void Undying_WhenReceivingLethalDamage()
        {
            var creature = new BattleCreature(4, 10);
            ICreature undying = new UndyingAbility().Apply(creature);

            undying.TakeDamage(15);

            Assert.Equal(1, undying.Health);
            Assert.True(undying.IsAlive);
        }

        [Fact]
        public void Undying_ShouldNotReviveTwice()
        {
            var creature = new BattleCreature(4, 10);
            ICreature undying = new UndyingAbility().Apply(creature);

            undying.TakeDamage(15);
            undying.TakeDamage(5);

            Assert.Equal(0, undying.Health);
            Assert.False(undying.IsAlive);
        }
    }

    public class SpellTests
    {
        [Fact]
        public void StrengthSpell_ShouldIncreaseDamageBy5()
        {
            var creature = new BattleCreature(3, 10);
            var spell = new StrengthSpell();

            ICreature buffed = spell.Apply(creature);

            Assert.Equal(8, buffed.Damage);
        }

        [Fact]
        public void StrengthSpell_ApplyToDeadCreature()
        {
            var creature = new BattleCreature(3, 0);
            var spell = new StrengthSpell();

            Assert.Throws<InvalidOperationException>(() => spell.Apply(creature));
            Assert.Equal(3, creature.Damage);
        }

        [Fact]
        public void EnduranceSpell_ShouldIncreaseHealthBy5()
        {
            var creature = new BattleCreature(3, 10);
            var spell = new EnduranceSpell();

            ICreature buffed = spell.Apply(creature);

            Assert.Equal(15, buffed.Health);
        }

        [Fact]
        public void EnduranceSpell_ApplyToDeadCreature()
        {
            var creature = new BattleCreature(3, 0);
            var spell = new EnduranceSpell();

            Assert.Throws<InvalidOperationException>(() => spell.Apply(creature));
            Assert.Equal(0, creature.Health);
        }

        [Fact]
        public void MagicMirror_ShouldSwapDamageAndHealth()
        {
            var creature = new BattleCreature(3, 10);
            var spell = new MagicMirrorSpell();

            ICreature swapped = spell.Apply(creature);

            Assert.Equal(10, swapped.Damage);
            Assert.Equal(3, swapped.Health);
        }

        [Fact]
        public void MagicMirror_ApplyToDeadCreature()
        {
            var creature = new BattleCreature(3, 0);
            var spell = new MagicMirrorSpell();

            Assert.Throws<InvalidOperationException>(() => spell.Apply(creature));
            Assert.Equal(0, creature.Health);
            Assert.Equal(3, creature.Damage);
        }

        [Fact]
        public void ProtectionAmulet_ShouldApplyMagicShield()
        {
            var creature = new BattleCreature(3, 10);
            var spell = new ProtectionAmuletSpell();

            ICreature protect = spell.Apply(creature);

            protect.TakeDamage(5);

            Assert.Equal(10, protect.Health); // Shield blocked
        }

        [Fact]
        public void ProtectionAmulet_ApplyToDeadCreature()
        {
            var creature = new BattleCreature(3, 0);
            var spell = new ProtectionAmuletSpell();

            Assert.Throws<InvalidOperationException>(() => spell.Apply(creature));
        }
    }

    public class CatalogTests
    {
        [Fact]
        public void Register_ShouldAddTemplate()
        {
            var catalog = new CreatureCatalog();
            var template = new CreatureTemplate("Test", () => new BattleCreature(1, 1));

            catalog.Register("test_key", template);

            Assert.True(catalog.Contains("test_key"));
        }

        [Fact]
        public void Register_WhenSameKeyUsed()
        {
            var catalog = new CreatureCatalog();
            var template1 = new CreatureTemplate("Warrior", () => new BattleCreature(3, 10));
            var template2 = new CreatureTemplate("SuperWarrior", () => new BattleCreature(5, 15));

            catalog.Register("warrior", template1);
            catalog.Register("warrior", template2); // Overwrite

            ICreature creature = catalog.Create("warrior");

            Assert.Equal(5, creature.Damage);
            Assert.Equal(15, creature.Health);
        }

        [Fact]
        public void Create_ShouldReturnIndependentInstances()
        {
            var catalog = new CreatureCatalog();
            var template = new CreatureTemplate("Test", () => new BattleCreature(5, 10));
            catalog.Register("test", template);

            ICreature creature1 = catalog.Create("test");
            ICreature creature2 = catalog.Create("test");
            creature1.TakeDamage(3);

            Assert.Equal(7, creature1.Health);
            Assert.Equal(10, creature2.Health);
        }

        [Fact]
        public void Catalog_RegisterMultipleFactories()
        {
            var catalog = new CreatureCatalog();

            catalog.Register("RageBeast", new AnalystCreatureFactory().Build());
            catalog.Register("Berserk", new UndyingCreatureFactory().Build());
            catalog.Register("AncientMage", new SorcererCreatureFactory().Build());
            catalog.Register("Doppelganger", new DoppelCreatureFactory().Build());

            ICreature rageBeast1 = catalog.Create("RageBeast");
            ICreature rageBeast2 = catalog.Create("RageBeast");
            ICreature berserk = catalog.Create("Berserk");
            ICreature mage = catalog.Create("AncientMage");
            ICreature doppelganger = catalog.Create("Doppelganger");

            Assert.NotNull(rageBeast1);
            Assert.NotNull(berserk);
            Assert.NotNull(mage);
            Assert.NotNull(doppelganger);

            Assert.NotSame(rageBeast1, rageBeast2);

            Assert.Equal(2, rageBeast1.Damage);
            Assert.Equal(4, rageBeast1.Health);

            Assert.Equal(4, berserk.Damage);
            Assert.Equal(4, berserk.Health);

            Assert.Equal(5, mage.Damage);
            Assert.Equal(2, mage.Health);

            Assert.Equal(1, doppelganger.Damage);
            Assert.Equal(1, doppelganger.Health);
        }

        [Fact]
        public void Create_WhenKeyNotFound()
        {
            var catalog = new CreatureCatalog();

            Assert.Throws<KeyNotFoundException>(() => catalog.Create("nonexistent"));
        }
    }

    public class PlayerBoardTests
    {
        [Fact]
        public void AddCreature_ShouldIncreaseCount()
        {
            var board = new PlayerBoard();
            var creature = new BattleCreature(1, 1);

            board.AddCreature(creature);

            Assert.Equal(1, board.Count);
        }

        [Fact]
        public void AddCreature_WhenExceedingMaxCreatures()
        {
            var board = new PlayerBoard();
            for (int i = 0; i < 7; i++)
            {
                board.AddCreature(new BattleCreature(1, 1));
            }

            Assert.Throws<InvalidOperationException>(() =>
                board.AddCreature(new BattleCreature(1, 1)));
        }

        [Fact]
        public void ApplySpell_ShouldModifyCreature()
        {
            var board = new PlayerBoard();
            var creature = new BattleCreature(3, 10);
            int index = board.AddCreature(creature);
            var spell = new StrengthSpell();

            board.ApplySpell(index, spell);

            Assert.Equal(8, board.Creatures[index].Damage);
        }

        [Fact]
        public void PrepareBattle_ShouldReturnClones()
        {
            var board = new PlayerBoard();
            var creature = new BattleCreature(5, 10);
            board.AddCreature(creature);

            IReadOnlyList<ICreature> battleCreatures = board.PrepareBattle();
            battleCreatures[0].TakeDamage(5);

            Assert.Equal(10, board.Creatures[0].Health); // Original unchanged
            Assert.Equal(5, battleCreatures[0].Health); // Clone damaged
        }

        [Fact]
        public void PrepareBattle_WhenNoCreatures()
        {
            var board = new PlayerBoard();

            IReadOnlyList<ICreature> battleTeam = board.PrepareBattle();

            Assert.Empty(battleTeam);
        }
    }

    public class BattleTests
    {
        [Fact]
        public void Battle_WhenBothTeamsHaveNoValidAttackers()
        {
            var battle = new Battle();
            var teamA = new List<ICreature> { new BattleCreature(0, 10), new BattleCreature(0, 5) };
            var teamB = new List<ICreature> { new BattleCreature(0, 8), new BattleCreature(0, 12) };

            BattleResult result = battle.Run(teamA, teamB);

            Assert.Equal(BattleOutResult.Draw, result.GetResult);
        }

        [Fact]
        public void Battle_BetweenTeams()
        {
            var battle = new Battle();
            var teamA = new List<ICreature> { new BattleCreature(2, 10) };
            var teamB = new List<ICreature> { new BattleCreature(2, 10) };

            BattleResult result = battle.Run(teamA, teamB);

            Assert.NotEqual(BattleOutResult.Draw, result.GetResult);
        }

        [Fact]
        public void Battle_WhenOneTeamHasNoTargets()
        {
            var battle = new Battle();
            var teamA = new List<ICreature> { new BattleCreature(10, 20), new BattleCreature(10, 20) };
            var teamB = new List<ICreature> { new BattleCreature(1, 1) };

            BattleResult result = battle.Run(teamA, teamB);

            // Assert
            Assert.Equal(BattleOutResult.TeamAWin, result.GetResult);
        }

        [Fact]
        public void Battle_AWinWhenBHasNoCreatures()
        {
            ICreatureCatalog catalog = CreatedCatalog();
            var battle = new Battle();
            var service = new GameService(catalog, battle);

            IBoard boardA = service.CrateBoard();
            IBoard boardB = service.CrateBoard();

            service.AddCreatureCatalog(boardA, "RageBeast");

            BattleResult result = service.Fight(boardA, boardB);

            Assert.Equal(BattleOutResult.TeamAWin, result.GetResult);
        }

        [Fact]
        public void Battle_WhenNoAttackers()
        {
            ICreatureCatalog catalog = CreatedCatalog();
            var battle = new Battle();
            var service = new GameService(catalog, battle);

            IBoard boardA = service.CrateBoard();
            IBoard boardB = service.CrateBoard();

            service.AddExistCreature(boardA, new BattleCreature(0, 10));
            service.AddExistCreature(boardB, new BattleCreature(0, 10));

            BattleResult result = service.Fight(boardA, boardB);

            Assert.Equal(BattleOutResult.Draw, result.GetResult);
        }

        [Fact]
        public void Combat_SorcererVsFighter()
        {
            ICreatureCatalog catalog = CreatedCatalog();
            var battle = new Battle();
            var service = new GameService(catalog, battle);

            IBoard boardA = service.CrateBoard();
            IBoard boardB = service.CrateBoard();

            // Sorcerer (5/2) with MagicShield + DoubleAttack
            service.AddCreatureCatalog(boardA, "AncientMage");

            // Fighter (1/6) with LastStand
            service.AddCreatureCatalog(boardB, "Fighter");

            BattleResult result = service.Fight(boardA, boardB);

            Assert.NotEqual(BattleOutResult.Draw, result.GetResult);
        }

        [Fact]
        public void SpellApplication_ShouldAffectOnlyBoardCreatures()
        {
            ICreatureCatalog catalog = CreatedCatalog();
            var battle = new Battle();
            var service = new GameService(catalog, battle);

            IBoard board1 = service.CrateBoard();
            IBoard board2 = service.CrateBoard();

            service.AddCreatureCatalog(board1, "RageBeast");
            service.AddCreatureCatalog(board2, "RageBeast");

            service.ApplySpell(board1, 0, new StrengthSpell());

            int damage1 = board1.Creatures[0].Damage;
            int damage2 = board2.Creatures[0].Damage;

            Assert.Equal(7, damage1); // 2 + 5
            Assert.Equal(2, damage2);
        }

        [Fact]
        public void MultipleModifiers_ShouldStack()
        {
            ICreatureCatalog catalog = CreatedCatalog();
            var battle = new Battle();
            var service = new GameService(catalog, battle);

            IBoard board = service.CrateBoard();
            service.AddCreatureCatalog(board, "RageBeast");

            service.ApplySpell(board, 0, new ProtectionAmuletSpell());
            service.ApplySpell(board, 0, new ProtectionAmuletSpell());

            IReadOnlyList<ICreature> battleTeam = board.PrepareBattle();
            battleTeam[0].TakeDamage(10);
            battleTeam[0].TakeDamage(10);
            int healthAfterTwoHits = battleTeam[0].Health;

            Assert.Equal(4, healthAfterTwoHits); // Both shields absorbed
        }
    }

    private static CreatureCatalog CreatedCatalog()
    {
        var catalog = new CreatureCatalog();

        catalog.Register("RageBeast", new AnalystCreatureFactory().Build());
        catalog.Register("Fighter", new LastStandCreatureFactory().Build());
        catalog.Register("Doppelganger", new DoppelCreatureFactory().Build());
        catalog.Register("Berserk", new UndyingCreatureFactory().Build());
        catalog.Register("AncientMage", new SorcererCreatureFactory().Build());

        return catalog;
    }
}

