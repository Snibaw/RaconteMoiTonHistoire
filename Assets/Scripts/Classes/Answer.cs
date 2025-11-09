using System;
using System.Collections.Generic;
using Unity.Android.Gradle.Manifest;
using UnityEngine;

public class Answer
{
    public int Id { get; set; } = -1; // Soon Creation Date
    public string FullText { get; set; } = "No detailed answer available.";
    public int QuestionId { get; set; } = -1;
    public string LastUpdated { get; set; } = DateTime.MinValue.ToString("yyyy-MM-dd'T'HH:mm:sszzz");
    
    //NOT DTO
    public Question Question { get; set; } = null;
    public int AuthorId { get; set; } = -1;
    public string AuthorName { get; set; } = "Unknown Author";
    public bool NeedSync { get; set; } = false;
    
    public Answer() {}
    
    public Answer( AnswerDto answer_dto )
    {
        Id = answer_dto.id;
        FullText = answer_dto.allText;
        LastUpdated = answer_dto.lastUpdated;
        QuestionId = answer_dto.questionId;
    }
    
    public Answer( AnswerSave answer_save )
    {
        Id = answer_save.data.id;
        FullText = answer_save.data.allText; ;
        LastUpdated = answer_save.data.lastUpdated;
        NeedSync = answer_save.needSync;
        QuestionId = answer_save.data.questionId;
    }

    public AnswerDto ToDto()
    {
        return new AnswerDto()
        {
            id = Id,
            questionId = QuestionId,
            allText = FullText,
            lastUpdated = LastUpdated
        };
    }
}
