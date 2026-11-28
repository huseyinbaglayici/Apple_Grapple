using DG.Tweening;
using UnityEngine;

namespace Project.Common.Tween
{
    public static class TweenExtensions
    {
        public static T Reusable<T>(this T tween) where T : DG.Tweening.Tween => tween.SetAutoKill(false).Pause();

        public static async Awaitable AwaitCompletion(this DG.Tweening.Tween tween)
        {
            while (tween.IsActive() && !tween.IsComplete()) await Awaitable.NextFrameAsync();
        }
    }
}