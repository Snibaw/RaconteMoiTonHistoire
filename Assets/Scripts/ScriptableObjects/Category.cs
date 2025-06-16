using UnityEngine;

[CreateAssetMenu(fileName = "NewCategory", menuName = "ScriptableObjects/Category")]
public class Category : ScriptableObject
{
    [ SerializeField ] private int categoryId;
    [ SerializeField ] private string categoryName;
    [SerializeField] private Sprite categoryIcon;
    [SerializeField] private Color categoryColor;
    [SerializeField] private Color categoryBackgroundColor;
    
    public int CategoryId => categoryId;
    public string CategoryName => categoryName;
    public Sprite CategoryIcon => categoryIcon;
    public Color CategoryColor => categoryColor;
    public Color CategoryBackgroundColor => categoryBackgroundColor;
}
