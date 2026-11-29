using UnityEngine;

namespace Project.Game.Models
{
    [CreateAssetMenu(menuName = "Project/Unit Profile Config", fileName = "UnitProfileConfig")]
    public sealed class UnitProfileConfig : ScriptableObject
    {
        [SerializeField] private string _nickname;
        [SerializeField] private Sprite _flag;
        [SerializeField] private Sprite _body;
        [SerializeField] private Sprite _leftLeg;
        [SerializeField] private Sprite _rightLeg;

        public string Nickname => _nickname;
        public Sprite Flag => _flag;
        public Sprite Body => _body;
        public Sprite LeftLeg => _leftLeg;
        public Sprite RightLeg => _rightLeg;
    }
}
