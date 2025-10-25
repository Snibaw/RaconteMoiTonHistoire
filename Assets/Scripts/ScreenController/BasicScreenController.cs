using UnityEngine;

public abstract class BasicScreenController : MonoBehaviour
{
    private static BasicScreenController currentScreen;

    public static void Show( BasicScreenController new_screen )
    {
        if( currentScreen != null )
        {
            currentScreen.OnHide();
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