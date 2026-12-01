using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Game.UI
{
    public sealed class NameplateUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text _nickname;
        [SerializeField] private Image _flag;

        public void Set(string nickname, Sprite flag)
        {
            _nickname.text = nickname;
            _flag.sprite = flag;
        }
    }
}
