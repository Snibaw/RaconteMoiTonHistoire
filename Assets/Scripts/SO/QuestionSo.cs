using System;
using UnityEngine;
using UnityEngine.Serialization;

[ CreateAssetMenu( fileName = "QuestionSo", menuName = "Scriptable Objects/QuestionSo" ) ]
public class QuestionSo : ScriptableObject
{
    [ FormerlySerializedAs( "questionId" ) ]
    [ SerializeField ] private int id;
    [ SerializeField ] private string shortText;
    [ SerializeField ] private string fullText;
    [ SerializeField ] private CategorySo categorySo;

    public int ID => id;
    public string ShortText => shortText;
    public string FullText => fullText;
    public CategorySo CategorySo => categorySo;
}