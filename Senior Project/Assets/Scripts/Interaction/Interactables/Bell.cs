using System;
using Animancer;
using MonsterStates;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;
public class Bell : MonoBehaviour
{
    public UnityEngine.Events.UnityEvent OnBellTrigger;
    bool _canRing = true;
    public void OnTriggerEnter(Collider other)
    {
        //I made this check whether the player controller exists but I wonder if 
        //even the bear can trigger the bell by hitting it or something, seems funny.
        if(other.GetComponent<PlayerController>())
        {
            OnBellTrigger.Invoke();
        }
        
    }

    // public void TestFunc()
    // {
    //     Debug.Log("Rang bell");
    // }
}
