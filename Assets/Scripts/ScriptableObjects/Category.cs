using UnityEngine;

[CreateAssetMenu(fileName = "NewCategory", menuName = "ScriptableObjects/Category")]
public class Category : ScriptableObject
{
    [ SerializeField ] private int categoryId;
    
    public int CategoryId => categoryId;
}
