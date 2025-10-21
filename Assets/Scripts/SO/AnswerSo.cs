using UnityEngine;
using UnityEngine.Serialization;

[ CreateAssetMenu( fileName = "AnswerSo", menuName = "Scriptable Objects/AnswerSo" ) ]
public class AnswerSo : ScriptableObject
{
    [ SerializeField ] private int id;
    [ SerializeField ] private string shortText;
    [ SerializeField ] private string fullText;
    [ SerializeField ] private int authorId;
    [ SerializeField ] private string authorName;
    [ SerializeField ] private QuestionSo questionSo;

    public int ID => id;
    public string ShortText => shortText;
    public string FullText => fullText;
    public int AuthorId => authorId;
    public string AuthorName => authorName;
    public QuestionSo QuestionSo => questionSo;
}