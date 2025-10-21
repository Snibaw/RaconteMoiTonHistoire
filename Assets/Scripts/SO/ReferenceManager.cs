using UnityEngine;
using UnityEngine.Serialization;

public class ReferenceManager : MonoBehaviour
{

    private static ReferenceManager instance;
    [ SerializeField ] private ReferenceSo referenceSo;

    public ReferenceSo ReferenceSo => referenceSo;
    public static ReferenceManager Instance
    {
        get
        {
            if( instance == null )
            {
                instance = FindFirstObjectByType<ReferenceManager>();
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
}