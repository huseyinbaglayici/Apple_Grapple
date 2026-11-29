using Project.Game.Models;
using Project.Game.UI;
using UnityEngine;

namespace Project.Game.Controllers.Unit
{
    public sealed class UnitIdentityController : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _body;
        [SerializeField] private SpriteRenderer _leftLeg;
        [SerializeField] private SpriteRenderer _rightLeg;
        [SerializeField] private UnitHudUI _hud;

        public void Apply(UnitProfileConfig profile)
        {
            _body.sprite = profile.Body;
            _leftLeg.sprite = profile.LeftLeg;
            _rightLeg.sprite = profile.RightLeg;
            _hud.SetIdentity(profile.Nickname, profile.Flag);
        }
    }
}
