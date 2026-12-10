using DG.Tweening;
using UnityEngine;
using Sirenix.OdinInspector;

public class Lever : MonoBehaviour
{
    [Header("Lever Settings")]
    [SerializeField, ReadOnly] private bool _isOpen = false;   // Determines whether the lever starts open or closed.
    [SerializeField] private bool _needPressurePlate = false; // Determines whether the lever requires a pressure plate.
    [SerializeField] private PressurePlate _pressurePlate;
    [SerializeField] private DoorOpener _doorOpener;
    [SerializeField] private float _animationDuration = 0.5f; // Controls how quickly the lever rotates.
    [SerializeField] private Ease _animationEase = Ease.Linear; // Controls how quickly the lever rotates.
    [SerializeField] private Transform _leverRotator; // Transform responsible for rotating the lever.

    [Header("Lever Rotation Angles")]
    [SerializeField] private Vector3 _closedRotation = new Vector3(-60, 0, 0); // Lever rotation when closed.
    [SerializeField] private Vector3 _openRotation = new Vector3(0, 0, 0);   // Lever rotation when open.
    private Vector3 _startLeverRotation;

    [Header("Door Rotation Angles")]
    [SerializeField] private Transform _doorRotator;
    [SerializeField] private Vector3 _closedDoorRotation = new Vector3(0, 0, 0); // Door rotation when closed.
    [SerializeField] private Vector3 _openDoorRotation = new Vector3(0, -90, 0);   // Door rotation when open.
    private Vector3 _startDoorRotation;

    private void Awake()
    {
        _startLeverRotation = _leverRotator.localEulerAngles;
        _startDoorRotation = _doorRotator.localEulerAngles;

        // Only search the scene if you didn't drag the plate into the Inspector
        if (_pressurePlate == null)
        {
            _pressurePlate = FindFirstObjectByType<PressurePlate>();
        }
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
        // Ensure a pressure plate was found before checking it
        if (_pressurePlate == null)
            return false;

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
        
        // Toggle the door to open.
        _isOpen = true;
        
        if (_needPressurePlate)
        {
           _doorOpener.Unlock(); 
           AnimateDoor();
        }        
        AnimateLever();
        
    }
    

    private void AnimateLever()
    {
        _leverRotator.DOKill();
        
        Vector3 targetEulerAngles = _isOpen ? _openRotation : _closedRotation; 
        _leverRotator.DOLocalRotate(_startLeverRotation + targetEulerAngles, _animationDuration).SetEase(_animationEase);
    }

    private void AnimateDoor()
    {
        _doorRotator.DOKill();
        
        Vector3 targetEulerAngles = _isOpen ? _openDoorRotation : _closedDoorRotation; 
        _doorRotator.DOLocalRotate(_startDoorRotation + targetEulerAngles, _animationDuration).SetEase(_animationEase);
    }
}
