using System;
using Animancer;
using MonsterStates;
using Sirenix.OdinInspector;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
public class Bell : MonoBehaviour
{
    public UnityEngine.Events.UnityEvent OnBellTrigger;
    bool _canRing = true;
    

    public void OnTriggerEnter(Collider TargetHit)
    {
        
        if(TargetHit.GetComponent<PlayerController>())
        {
            OnBellTrigger.Invoke();
            //Debug.Log("Bell");
        }
        //Debug.Log(TargetHit.GetComponent<PlayerController>());
        
    }

    // public void TestFunc()
    // {
    //     Debug.Log("Rang bell");
    // }
}
