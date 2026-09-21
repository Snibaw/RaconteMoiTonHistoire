using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public abstract class BasicScreenController : MonoBehaviour
{
    [ SerializeField ] protected ScrollRect scrollRect;
    [ SerializeField ] protected RectTransform transformToRebuild;
        
    private static Stack<BasicScreenController> navigationStack = new Stack<BasicScreenController>();
    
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
        navigationStack.Pop();

        BasicScreenController nextScreen = navigationStack.Peek();

        if( nextScreen.ScreenType != currentScreen.ScreenType )
        {
            lastScreenOfTypeDict.Remove(currentScreen.ScreenType);
        }
        
        Show( navigationStack.Peek(), true );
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

    public static void Show( BasicScreenController new_screen, bool is_return = false )
    {
        if( currentScreen != null )
        {
            currentScreen.OnHide();
        }

        if( currentScreen != new_screen )
        {
            lastScreen = currentScreen;

            if( currentScreen != null && !is_return )
            {
                lastScreenOfTypeDict[ currentScreen.ScreenType ] = currentScreen;
            }
        }

        if( !is_return )
        {
            if( navigationStack.Count == 0 || navigationStack.Peek() != new_screen ) navigationStack.Push( new_screen );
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

    protected async virtual void OnShow()
    {
        scrollRect.verticalNormalizedPosition = 1f;
        UpdateStaticInfo();
        UpdateApiInfo();
        Utils.RebuildLayout( transformToRebuild );
        
        gameObject.SetActive( true );
        ToggleListeners( true );
        
        await DoApiCalls();
        UpdateApiInfo();

        Utils.RebuildLayout( transformToRebuild );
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

    protected abstract void UpdateStaticInfo();
    protected abstract void UpdateApiInfo();
    protected abstract Task DoApiCalls();
}