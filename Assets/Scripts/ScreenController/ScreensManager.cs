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

    public void Init()
    {
        foreach( BasicScreenController screen in allScreens )
        {
            screen.Init();
            BasicScreenController.Hide( screen );
        }

        if( firstScreen != null )
        {
            BasicScreenController.Show( firstScreen );
        }
    }
}