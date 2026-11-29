using Project.Core.Save;
using Project.Game.Models;

namespace Project.Game.Services
{
    public sealed class ProgressService
    {
        private const string Key = "progress";
        private readonly PlayerProgressData _model = JsonPrefs.Load<PlayerProgressData>(Key);

        public bool OnboardingDone => _model.OnboardingDone;

        public void CompleteOnboarding()
        {
            if (_model.OnboardingDone) return;
            _model.OnboardingDone = true;
            JsonPrefs.Save(Key, _model);
        }
    }
}
