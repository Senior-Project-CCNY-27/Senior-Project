using System;
using UnityEngine;
using UnityEngine.UI;

public class HealthIndicatorUI : MonoBehaviour
{
    private Animator _animator;
    private PlayerController _player;
    private Health _playerHealth;
    
    private void Awake()
    {
        _player =  FindFirstObjectByType<PlayerController>();
        _playerHealth = _player.GetComponent<Health>();
        _animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        _playerHealth.OnDamageTaken.AddListener(OnPlayerTakeDamage);
        _playerHealth.OnHeal.AddListener(OnPlayerHeal);
    }

    private void OnDisable()
    {
        _playerHealth.OnDamageTaken.RemoveListener(OnPlayerTakeDamage);
        _playerHealth.OnHeal.RemoveListener(OnPlayerHeal);
    }

    private void OnPlayerTakeDamage(int health)
    {
        _animator.SetTrigger("TakeDamage");
    }
    
    private void OnPlayerHeal(int healAmount)
    {
        _animator.Play("hpFull");
    }
}
