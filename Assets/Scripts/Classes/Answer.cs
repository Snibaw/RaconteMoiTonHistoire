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
    public int QuestionId { get; set; } = -1;
    public bool NeedSync { get; set; } = false;
    
    public Answer() {}
    
    public Answer( AnswerDto answer_dto )
    {
        Id = answer_dto.id;
        ShortText = answer_dto.shortText;
        FullText = answer_dto.allText; ;
        LastUpdated = Utils.ParseDateTime( answer_dto.lastUpdated );
        QuestionId = answer_dto.questionId;
    }
    
    public Answer( AnswerSave answer_save )
    {
        Id = answer_save.data.id;
        ShortText = answer_save.data.shortText;
        FullText = answer_save.data.allText; ;
        LastUpdated = Utils.ParseDateTime( answer_save.data.lastUpdated );
        NeedSync = answer_save.needSync;
        QuestionId = answer_save.data.questionId;
    }
    
    public Answer( int id, int question_id, string all_text, string short_text, string last_updated )
    {
        Id = id;
        ShortText = short_text;
        FullText = all_text;
        LastUpdated = Utils.ParseDateTime( last_updated );
        QuestionId = question_id;
    }
}
