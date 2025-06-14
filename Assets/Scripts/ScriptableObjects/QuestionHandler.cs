using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewQuestionHandler", menuName = "ScriptableObjects/QuestionHandler")]
public class QuestionHandler : ScriptableObject
{
    [SerializeField] private List<Category> categories;
    [SerializeField] private List<Question> questions;
    
    public List<Category> Categories => categories;
    public List<Question> Questions => questions;
}
