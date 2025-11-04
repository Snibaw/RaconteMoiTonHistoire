using UnityEngine;

public class ScreensManager : MonoBehaviour
{
    [ SerializeField ] private BasicScreenController[] allScreens;
    [ SerializeField ] private BasicScreenController firstScreen;

    private static ScreensManager instance;
    
    public static ScreensManager Instance
    {
        get
        {
            if( instance == null )
            {
                instance = FindFirstObjectByType<ScreensManager>();
            }

            return instance;
        }
        private set => instance = value;
    }
    
    private void Awake()
    {
        if( Instance == null )
        {
            Instance = this;
            DontDestroyOnLoad( gameObject );
        }
        else if( instance != this )
        {
            Destroy( gameObject );
        }
    }

    public void Init(bool show_first_screen = true)
    {
        BasicScreenController currentScreen = BasicScreenController.CurrentScreen;
        foreach( BasicScreenController screen in allScreens )
        {
            screen.Init();
            BasicScreenController.Hide( screen );
        }

        BasicScreenController screenToShow = show_first_screen ? firstScreen : currentScreen;
        if( screenToShow != null )
        {
            BasicScreenController.Show( screenToShow );
        }
    }
}