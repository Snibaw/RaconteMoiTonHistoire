using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CategoryListSo", menuName = "Scriptable Objects/CategoryListSo")]
public class CategoryListSo : ScriptableObject
{
    [SerializeField] private List<CategorySo> categories;
    
    public List<CategorySo> Categories => categories;
}
