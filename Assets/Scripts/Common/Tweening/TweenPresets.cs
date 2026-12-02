using DG.Tweening;
using UnityEngine;

namespace Project.Common.Tweening
{
    public static class TweenPresets
    {
        private const float PopDuration = 0.25f;
        private const float PopOutDuration = 0.175f;
        private const float PopFromScale = 0.8f;
        private const float FadeDuration = 0.2f;
        private const float PressScale = 0.92f;
        private const float PressDuration = 0.08f;
        private const float ReleaseDuration = 0.15f;

        public static Tweener PopIn(Transform target)
        {
            target.DOKill();
            target.localScale = Vector3.one * PopFromScale;
            return target.DOScale(1f, PopDuration).SetEase(Ease.OutBack).SetUpdate(true);
        }

        public static Tweener PopOut(Transform target)
        {
            target.DOKill();
            return target.DOScale(PopFromScale, PopOutDuration).SetEase(Ease.InBack).SetUpdate(true);
        }

        public static Tweener FadeIn(CanvasGroup group)
        {
            group.alpha = 0f;
            return Fade(group, 1f).SetEase(Ease.OutQuad);
        }

        public static Tweener FadeOut(CanvasGroup group) => Fade(group, 0f).SetEase(Ease.InQuad);

        public static Tweener Press(Transform target) =>
            target.DOScale(PressScale, PressDuration).SetEase(Ease.OutQuad).SetUpdate(true);

        public static Tweener Release(Transform target) =>
            target.DOScale(1f, ReleaseDuration).SetEase(Ease.OutBack).SetUpdate(true);

        private static Tweener Fade(CanvasGroup group, float alpha)
        {
            group.DOKill();
            return group.DOFade(alpha, FadeDuration).SetUpdate(true);
        }
    }
}