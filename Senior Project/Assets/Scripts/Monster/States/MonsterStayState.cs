using Animancer;
using Sirenix.OdinInspector;
using UnityEngine;

namespace MonsterStates
{
    public class MonsterStayState : State
    {
        [Header("References")]
        [SerializeField, Required] private MonsterController _monster;

        [Header("Animation")]
        [SerializeField] private ClipTransition _animationClip;
        
        [Header("Config")]
        [SerializeField] private float _rotateSpeed = 5f;
        
        private protected override void OnEnter()
        {
            _monster.Animator.Play(_animationClip, 0.1f);
        }

        private protected override void OnExit()
        {
            
        }

        private protected override void OnTick()
        {
            _monster.GraduallyLookAt(_monster.PlayerTransform.position, _rotateSpeed);
        }

        private protected override void OnFixedTick()
        {
            
        }
    }
}