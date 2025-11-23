using System.Collections.Generic;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.Events;

public abstract class BasicScreenController : MonoBehaviour
{
    private static BasicScreenController currentScreen;
    private static BasicScreenController lastScreen;

    public static BasicScreenController CurrentScreen => currentScreen;
    public static BasicScreenController LastScreen => lastScreen;

    public EScreenType ScreenType;
    public bool isFirstScreenOfType = false;

    private static Dictionary<EScreenType, BasicScreenController> firstScreenOfTypeDict = new Dictionary<EScreenType, BasicScreenController>();
    private static Dictionary<EScreenType, BasicScreenController> lastScreenOfTypeDict = new Dictionary<EScreenType, BasicScreenController>();

    public static UnityEvent<EScreenType> onScreenChangedEvent = new UnityEvent<EScreenType>();

    public static void ShowLastScreen()
    {
        Show( lastScreen );
    }

    public static void ShowScreenOfType( EScreenType screen_type )
    {
        if( NavigationUtils.CurrentScreenType == screen_type ) ShowFirstScreenOfType( screen_type );
        else ShowLastScreenOfType( screen_type );
    }

    private static void ShowFirstScreenOfType( EScreenType screen_type )
    {
        if( firstScreenOfTypeDict.TryGetValue( screen_type, out BasicScreenController screen ) )
        {
            Show( screen );
            return;
        }

        Debug.LogWarning( "No first screen of type " + screen_type + " found." );
    }

    private static void ShowLastScreenOfType( EScreenType screen_type )
    {
        if( lastScreenOfTypeDict.TryGetValue( screen_type, out BasicScreenController screen ) )
        {
            Show( screen );
            return;
        }

        ShowFirstScreenOfType( screen_type );
    }

    public static void Show( BasicScreenController new_screen )
    {
        if( currentScreen != null )
        {
            currentScreen.OnHide();
        }

        if( currentScreen != new_screen )
        {
            lastScreen = currentScreen;

            if( currentScreen != null )
            {
                lastScreenOfTypeDict[ currentScreen.ScreenType ] = currentScreen;
            }
        }

        currentScreen = new_screen;

        if( currentScreen != null )
        {
            NavigationUtils.CurrentScreenType = currentScreen.ScreenType;
            onScreenChangedEvent.Invoke( currentScreen.ScreenType );
            currentScreen.OnShow();
        }
    }

    public static void Hide( BasicScreenController screen )
    {
        if( screen == null )
            return;

        screen.OnHide();

        if( currentScreen == screen )
        {
            currentScreen = null;
        }
    }

    protected virtual void OnShow()
    {
        gameObject.SetActive( true );
        ToggleListeners( true );
    }

    protected virtual void OnHide()
    {
        ToggleListeners( false );
        gameObject.SetActive( false );
    }

    protected virtual void ToggleListeners( bool toggle )
    {
    }

    public virtual void Init()
    {
        if( isFirstScreenOfType )
        {
            firstScreenOfTypeDict.TryAdd( ScreenType, this );
        }
    }
}