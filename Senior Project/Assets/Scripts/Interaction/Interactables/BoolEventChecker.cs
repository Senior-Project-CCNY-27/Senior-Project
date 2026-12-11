using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

public class BoolEventChecker : MonoBehaviour
{
    [System.Serializable]
    public class BoolEventStatus
    {
        public bool RequiredStatus;
        [ReadOnly] public bool CurrentStatus;
        public BoolScriptableEvent BoolEvent;

        public void Init()
        {
            BoolEvent.OnEventFired += OnBoolEventFired;
        }

        public void Dispose()
        {
            BoolEvent.OnEventFired -= OnBoolEventFired;
        }

        private void OnBoolEventFired(bool value)
        {
            CurrentStatus = value;
        }
    }
    
    [SerializeField] private List<BoolEventStatus> _requiredBoolEvents = new List<BoolEventStatus>();
    [field: SerializeField, ReadOnly] public bool AreBoolEventsSatisfied { get; private set; }
    
    [field: SerializeField] public UnityEvent<bool> OnBoolEventsSatisfied { get; private set; } = new();
    [field: SerializeField] public UnityEvent OnBoolEventsSatisfiedTrue { get; private set; } = new();
    [field: SerializeField] public UnityEvent OnBoolEventsSatisfiedFalse { get; private set; } = new();
    
    private void Start()
    {
        foreach (BoolEventStatus eventStatus in _requiredBoolEvents)
            eventStatus.Init();
    }

    private void OnDestroy()
    {
        foreach (BoolEventStatus eventStatus in _requiredBoolEvents)
            eventStatus.Dispose();
    }

    private void Update()
    {
        bool status = true;
        foreach (BoolEventStatus eventStatus in _requiredBoolEvents)
        {
            if (eventStatus.RequiredStatus != eventStatus.CurrentStatus)
                status = false;
        }

        if (status != AreBoolEventsSatisfied)
        {
            AreBoolEventsSatisfied = status;
            OnBoolEventsSatisfied?.Invoke(AreBoolEventsSatisfied);
            
            if(status)
                OnBoolEventsSatisfiedTrue?.Invoke();
            else
                OnBoolEventsSatisfiedFalse?.Invoke();
        }
    }
}