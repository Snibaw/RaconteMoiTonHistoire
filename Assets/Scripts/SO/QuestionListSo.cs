using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "QuestionListSo", menuName = "Scriptable Objects/QuestionListSo")]
public class QuestionListSo : ScriptableObject
{
    [SerializeField] private QuestionSo dailyQuestion;
    [Header("Questions")]
    [SerializeField] private List<QuestionSo> questions;
    
    public QuestionSo DailyQuestion => dailyQuestion;
    public List<QuestionSo> Questions => questions;
}