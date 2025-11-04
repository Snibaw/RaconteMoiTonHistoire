using System;
using System.Collections.Generic;
using Unity.Android.Gradle.Manifest;
using UnityEngine;

public class Answer
{
    public int Id { get; set; } = -1;
    public string ShortText { get; set; } = "Unknown Answer";
    public string FullText { get; set; } = "No detailed answer available.";
    public int AuthorId { get; set; } = -1;
    public string AuthorName { get; set; } = "Unknown Author";
    public DateTime LastUpdated { get; set; } = DateTime.MinValue;
    public Question Question { get; set; } = null;
    
    public Answer() {}
    
    public Answer(AnswerSo answer_so)
    {
        Id = answer_so.ID;
        ShortText = answer_so.ShortText;
        FullText = answer_so.FullText;
        AuthorId = answer_so.AuthorId;
        AuthorName = answer_so.AuthorName;
        Question = QuestionUtils.Questions[answer_so.QuestionSo.ID];
        LastUpdated = DateTime.Now;
    }
    
    public Answer( AnswerDto answer_dto )
    {
        Id = answer_dto.id;
        ShortText = answer_dto.shortText;
        FullText = answer_dto.allText; ;
        LastUpdated = DateTime.Parse( answer_dto.lastUpdated );
    }
}
