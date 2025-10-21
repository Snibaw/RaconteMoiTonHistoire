using UnityEngine;
using UnityEngine.Serialization;

[ CreateAssetMenu( fileName = "CategorySo", menuName = "Scriptable Objects/CategorySo" ) ]
public class CategorySo : ScriptableObject
{
    [ FormerlySerializedAs( "categoryId" ) ]
    [ SerializeField ] private int id;
    [ FormerlySerializedAs( "categoryName" ) ]
    [ SerializeField ] private string title;
    [ FormerlySerializedAs( "categoryIcon" ) ]
    [ SerializeField ] private Sprite icon;
    [ FormerlySerializedAs( "categoryColor" ) ]
    [ SerializeField ] private Color color;
    [ FormerlySerializedAs( "categoryBackgroundColor" ) ]
    [ SerializeField ] private Color backgroundColor;

    public int ID => id;
    public string Title => title;
    public Sprite Icon => icon;
    public Color Color => color;
    public Color BackgroundColor => backgroundColor;
}