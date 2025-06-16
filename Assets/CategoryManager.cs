using System.Collections.Generic;
using UnityEngine;

public class CategoryManager : MonoBehaviour
{
    [SerializeField] private List<CategoryRef> categoryRefs;
    void Start()
    {
        int min = Mathf.Min(categoryRefs.Count, QuestionController.Instance.QuestionHandler.Categories.Count);

        for( int i = 0; i < min; i++ )
        {
            Category category = QuestionController.Instance.QuestionHandler.Categories[i];
            categoryRefs[i].SetCategory(category, QuestionController.CategoryStats[category].Percentage);
        }
    }
}
