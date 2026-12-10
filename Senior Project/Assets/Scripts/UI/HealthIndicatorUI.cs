using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

public class HealthIndicatorUI : MonoBehaviour
{
    [SerializeField, Required] private Image _hpFull;
    [SerializeField, Required] private Image _hpNotFull;

    private PlayerController _player;
    private Health _playerHealth;
    
    private void Start()
    {
        _player =  FindFirstObjectByType<PlayerController>();
        _playerHealth = _player.GetComponent<Health>();
    }

    private void Update()
    {
        if (_playerHealth.CurrentHealth < _playerHealth.MaxHealth)
        {
            _hpFull.enabled = false;
            _hpNotFull.enabled = true;
        }
        else
        {
            _hpFull.enabled = true;
            _hpNotFull.enabled = false;
        }
    }
}
