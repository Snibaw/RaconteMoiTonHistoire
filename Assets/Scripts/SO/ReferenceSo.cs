using UnityEngine;
using UnityEngine.Serialization;

[ CreateAssetMenu( fileName = "ReferenceSo", menuName = "Scriptable Objects/ReferenceSo" ) ]
public class ReferenceSo : ScriptableObject
{
    [ Header( "Params" ) ]
    [ SerializeField ] private ParamsSo paramsSo;
    [ Header( "References" ) ]
    [ SerializeField ] private CategoryListSo categoryListSo;
    [ SerializeField ] private QuestionListSo questionListSo;
    [ SerializeField ] private AnswerListSo answerListSo;

    public ParamsSo ParamsSo => paramsSo;
    public CategoryListSo CategoryListSo => categoryListSo;
    public QuestionListSo QuestionListSo => questionListSo;
    public AnswerListSo AnswerListSo => answerListSo;
}