namespace Project.Game.Controllers.Unit
{
    public static class UnitStrengthRules
    {
        private const int ClearLead = 2;

        public static bool IsOutgunned(int mySwords, int theirSwords) =>
            theirSwords > 0 && (mySwords == 0 || theirSwords - mySwords >= ClearLead);
    }
}
