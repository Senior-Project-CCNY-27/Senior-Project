using UnityEngine;
using UnityEngine.UI;

public class HealthIndicatorUI : MonoBehaviour
{
    private Animator _animator;
    private PlayerController _player;
    private Health _playerHealth;
    
    private void Start()
    {
        _player =  FindFirstObjectByType<PlayerController>();
        _playerHealth = _player.GetComponent<Health>();
        _animator = GetComponent<Animator>();
        _playerHealth.OnDamageTaken.AddListener(OnPlayerTakeDamage);
    }

    private void OnPlayerTakeDamage(int health)
    {
        _animator.SetTrigger("TakeDamage");
    }
}
