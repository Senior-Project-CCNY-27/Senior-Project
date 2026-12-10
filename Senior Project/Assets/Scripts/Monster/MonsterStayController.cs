using System;
using MonsterStates;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;

public class MonsterStayController : MonoBehaviour
{
    [SerializeField, Required] private StateMachine _stateMachine;
    
    [SerializeField, Required] private MonsterStayState _calmStayState;
    [SerializeField, Required] private MonsterStayState _agitatedStayState;

    private void OnEnable()
    {
        InputManager.Instance.Actions.Player.ToggleStay.performed += OnToggleStay;
    }

    private void OnDisable()
    {
        if (InputManager.Instance != null)
            InputManager.Instance.Actions.Player.ToggleStay.performed -= OnToggleStay;
    }

    private void OnToggleStay(InputAction.CallbackContext context)
    {
        ToggleStay();
    }

    [Button("Toggle Stay", ButtonSizes.Large)]
    public void ToggleStay()
    {
        StateMachine currentSubStateMachine = null;
        MonsterStayState stayState = null;
        if (_stateMachine.CurrentState is MonsterCalmSuperState calmSuperState)
        {
            currentSubStateMachine = calmSuperState.SubStateMachine;
            stayState = _calmStayState;
        }
        else if (_stateMachine.CurrentState is MonsterAgitatedSuperState agitatedSuperState)
        {
            currentSubStateMachine = agitatedSuperState.SubStateMachine;
            stayState = _agitatedStayState;
        }

        if (currentSubStateMachine == null || stayState == null)
            return;
        
        if(currentSubStateMachine.CurrentState == stayState)
            currentSubStateMachine.ChangeState(currentSubStateMachine.InitialState);
        else
            currentSubStateMachine.ChangeState(stayState);  
    }
}