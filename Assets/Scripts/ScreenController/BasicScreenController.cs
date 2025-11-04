using UnityEngine;

public abstract class BasicScreenController : MonoBehaviour
{
    private static BasicScreenController currentScreen;
    private static BasicScreenController lastScreen;

    public static BasicScreenController CurrentScreen => currentScreen;
    public static BasicScreenController LastScreen => lastScreen;

    public static void ShowLastScreen()
    {
        Show( lastScreen );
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
        }
        
        currentScreen = new_screen;

        if( currentScreen != null )
        {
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
    }
}