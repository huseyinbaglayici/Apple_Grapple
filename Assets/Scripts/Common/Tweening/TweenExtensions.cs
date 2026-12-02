using DG.Tweening;
using UnityEngine;

namespace Project.Common.Tweening
{
    public static class TweenExtensions
    {
        public static T Reusable<T>(this T tween) where T : Tween => tween.SetAutoKill(false).Pause();

        public static async Awaitable AwaitCompletion(this Tween tween)
        {
            while (tween.IsActive() && !tween.IsComplete()) await Awaitable.NextFrameAsync();
        }
    }
}