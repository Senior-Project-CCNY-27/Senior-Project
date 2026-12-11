using DG.Tweening;
using UnityEngine;
using Sirenix.OdinInspector;
using UnityEngine.Events;

public class Lever : MonoBehaviour
{
    [Header("Lever Settings")]
    [SerializeField, ReadOnly] private bool _isOpen = false;   // Determines whether the lever starts open or closed.
    [SerializeField] private bool _isRealLever = false; // Determines if the lever is real or not 
    [SerializeField] private float _animationDuration = 0.5f; // Controls how quickly the lever rotates.
    [SerializeField] private Ease _animationEase = Ease.Linear; // Controls how quickly the lever rotates.
    [SerializeField] private Transform _leverRotator; // Transform responsible for rotating the lever.

    [Header("Lever Rotation Angles")]
    [SerializeField] private Vector3 _closedRotation = new Vector3(-60, 0, 0); // Lever rotation when closed.
    [SerializeField] private Vector3 _openRotation = new Vector3(0, 0, 0);   // Lever rotation when open.
    private Vector3 _startLeverRotation;

    [SerializeField] private UnityEvent<bool> _onToggled = new();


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
        if (_isOpen)
            return false;
        
        // Check if Pressure plate is pressed.
        return true; 
    }

    public void ToggleLever()
    {
        // Prevent interaction if pressure plate is not pressed or used already.
        if (!CanInteract())
        {
            return;
        }
        
        _isOpen = true;
        _onToggled?.Invoke(_isOpen);

        AnimateLever();     
    }
    

    private void AnimateLever()
    {
        _leverRotator.DOKill();
        
        Vector3 targetEulerAngles = _isOpen ? _openRotation : _closedRotation; 
        _leverRotator.DOLocalRotate(_startLeverRotation + targetEulerAngles, _animationDuration).SetEase(_animationEase);
    }
}
