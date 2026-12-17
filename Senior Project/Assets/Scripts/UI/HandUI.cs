using System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

public class HandUI : MonoBehaviour
{
    private PlayerPickupController _playerPickup;
    private Health _playerHealth;
    [SerializeField, Required] private Image _image;
    [SerializeField, Required] private Sprite _defaultSprite;
    
    private void Awake()
    {
        _playerPickup = FindFirstObjectByType<PlayerPickupController>();
        _playerHealth = _playerPickup.GetComponent<Health>();
    }   

    private void LateUpdate()
    {
        if (_playerPickup.HeldPickupItem == null)
        {
            _image.sprite = _defaultSprite;
            return;
        }
        Sprite targetSprite = _playerPickup.HeldPickupItem.HeldSprite;
        if (_playerPickup.IsThrowing) 
            targetSprite = _playerPickup.HeldPickupItem.ChargeSprite;
        
        if (targetSprite == null)
        {
            _image.sprite = _defaultSprite;
            return;
        }
        _image.sprite = targetSprite;
    }
    
    
}
