using DG.Tweening;
using UnityEngine;
using Sirenix.OdinInspector;

public class Lever : MonoBehaviour
{
    [Header("Lever Settings")]
    [SerializeField, ReadOnly] private bool _isOpen = false;   // Determines whether the lever starts open or closed.
    [SerializeField] private bool _needPressurePlate = false; // Determines whether the lever requires a pressure plate.
    [SerializeField] private bool _isRealLever = false; // Determines if the lever is real or not 
    [SerializeField] private PressurePlate _pressurePlate;
    [SerializeField] private DoorOpener _doorOpener;
    [SerializeField] private float _animationDuration = 0.5f; // Controls how quickly the lever rotates.
    [SerializeField] private Ease _animationEase = Ease.Linear; // Controls how quickly the lever rotates.
    [SerializeField] private Transform _leverRotator; // Transform responsible for rotating the lever.

    [Header("Lever Rotation Angles")]
    [SerializeField] private Vector3 _closedRotation = new Vector3(-60, 0, 0); // Lever rotation when closed.
    [SerializeField] private Vector3 _openRotation = new Vector3(0, 0, 0);   // Lever rotation when open.
    private Vector3 _startLeverRotation;


    private void Awake()
    {
        _startLeverRotation = _leverRotator.localEulerAngles;
    }

    private void Start()
    {
        AnimateLever();
    }

    public bool CanInteract()
    {
        // If the lever doesnt need a pressure plate, allow anyone to interact.
        if (!_needPressurePlate)
            return true;

        if (_isOpen)
            return false;
        
        // Check if Pressure plate is pressed.
        return _pressurePlate.IsMonsterAbove || _pressurePlate.IsPlayerAbove == true; 
    }

    public void ToggleLever()
    {
        // Prevent interaction if pressure plate is not pressed or used already.
        if (!CanInteract())
        {
            return;
        }
        
        _isOpen = true;
        
        if (_needPressurePlate || _isRealLever)
        {
            _doorOpener.Unlock(); 
            _doorOpener.ToggleDoor();
        }   

        AnimateLever();     
    }
    

    private void AnimateLever()
    {
        _leverRotator.DOKill();
        
        Vector3 targetEulerAngles = _isOpen ? _openRotation : _closedRotation; 
        _leverRotator.DOLocalRotate(_startLeverRotation + targetEulerAngles, _animationDuration).SetEase(_animationEase);
    }
}
