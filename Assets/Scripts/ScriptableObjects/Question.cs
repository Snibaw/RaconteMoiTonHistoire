using UnityEngine;

[CreateAssetMenu(fileName = "NewQuestion", menuName = "ScriptableObjects/Question")]
public class Question : ScriptableObject
{
    [SerializeField] private int questionId;
    [SerializeField] private string displayText;
    [SerializeField] private string fullText;
    [SerializeField] private Category category;
    
    public int QuestionId => questionId;
    public string DisplayText => displayText;
    public string FullText => fullText;
    public Category Category => category;
}
