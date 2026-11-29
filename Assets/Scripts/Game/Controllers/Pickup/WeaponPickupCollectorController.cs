using Project.Game.Controllers.Weapon;
using UnityEngine;

namespace Project.Game.Controllers.Pickup
{
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class WeaponPickupCollectorController : MonoBehaviour
    {
        [SerializeField] private SwordGroupController _swords;

        private void OnTriggerEnter2D(Collider2D other)
        {
            var item = other.GetComponentInParent<WeaponPickupItemController>();
            if (item != null) item.StartCollect(transform, _swords.AddSword);
        }
    }
}
