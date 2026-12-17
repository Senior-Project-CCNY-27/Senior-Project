using MonsterStates;
using UnityEngine;

public class MonsterBellListener : MonoBehaviour
{
    [SerializeField] StateMachine _MonsterStateMachine;
    [SerializeField] MonsterCalmSuperState _CalmSuperState;

    public void OnBellHeard()
    {
        Debug.Log("Heard");
        _MonsterStateMachine.ChangeState(_CalmSuperState);
        if(_MonsterStateMachine.CurrentState == _CalmSuperState)
        {
            Debug.Log("Calmed Down Succesfuly");
        }
    }
}
