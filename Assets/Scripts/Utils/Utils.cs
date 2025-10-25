using UnityEngine;
using UnityEngine.Events;

public static class Utils
{
    public static void SetListener( this UnityEvent unity_event, UnityAction action, bool toggle )
    {
        unity_event.RemoveListener( action );

        if( toggle )
            unity_event.AddListener( action );
    }

    public static void SetListener<T>( this UnityEvent<T> unity_event, UnityAction<T> action, bool toggle )
    {
        unity_event.RemoveListener( action );

        if( toggle )
            unity_event.AddListener( action );
    }

    public static void SetListener<T1, T2>(this UnityEvent<T1, T2> unity_event, UnityAction<T1, T2> action, bool toggle)
    {
        unity_event.RemoveListener(action);

        if (toggle)
            unity_event.AddListener(action);
    }
    
    public static void DebugLogMessage( string message )
    {
        Debug.Log( message );
    }
}