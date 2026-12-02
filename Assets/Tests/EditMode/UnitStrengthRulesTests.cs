using NUnit.Framework;
using Project.Game.Controllers.Unit;

namespace Project.Tests
{
    public sealed class UnitStrengthRulesTests
    {
        [TestCase(0, 0)]
        [TestCase(3, 0)]
        public void UnarmedOpponentNeverOutguns(int mine, int theirs) =>
            Assert.IsFalse(UnitStrengthRules.IsOutgunned(mine, theirs));

        [Test]
        public void UnarmedUnitIsOutgunnedByAnySword() => Assert.IsTrue(UnitStrengthRules.IsOutgunned(0, 1));

        [TestCase(3, 3)]
        [TestCase(3, 4)]
        [TestCase(5, 2)]
        public void SmallLeadIsNotClear(int mine, int theirs) =>
            Assert.IsFalse(UnitStrengthRules.IsOutgunned(mine, theirs));

        [TestCase(1, 3)]
        [TestCase(3, 9)]
        public void LeadOfTwoOrMoreIsClear(int mine, int theirs) =>
            Assert.IsTrue(UnitStrengthRules.IsOutgunned(mine, theirs));
    }
}
