
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class RefreshLayout : MonoBehaviour
{
    [ SerializeField ] private int numberOfRefresh = 1;
    private RectTransform _layoutRoot;
    void OnEnable()
    {
        _layoutRoot = GetComponent<RectTransform>();
        RefreshLayoutNow();
    }

    public void RefreshLayoutNow()
    {
        StartCoroutine( Refresh() );
    }
    
    private IEnumerator Refresh()
    {
        for( int i = 0; i < numberOfRefresh; i++ )
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(_layoutRoot);
            yield return null;
        }
    }
}
