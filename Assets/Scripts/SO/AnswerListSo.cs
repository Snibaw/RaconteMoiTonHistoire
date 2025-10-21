using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AnswerListSo", menuName = "Scriptable Objects/AnswerListSo")]
public class AnswerListSo : ScriptableObject
{
    [SerializeField] private List<AnswerSo> answers;
    
    public List<AnswerSo> Answers => answers;
}
