using UnityEngine;

[ CreateAssetMenu( fileName = "CategorySo", menuName = "Scriptable Objects/CategorySo" ) ]
public class CategorySo : ScriptableObject
{
    [ SerializeField ] private int id;
    [ SerializeField ] private int order;
    [ SerializeField ] private string title;
    [ SerializeField ] private Sprite icon;
    [ SerializeField ] private Color color;
    [ SerializeField ] private Color backgroundColor;

    public int ID => id;
    public string Title => title;
    public Sprite Icon => icon;
    public Color Color => color;
    public Color BackgroundColor => backgroundColor;
}