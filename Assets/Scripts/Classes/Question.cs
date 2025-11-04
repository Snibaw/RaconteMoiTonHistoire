using System;
using System.Collections.Generic;
using Unity.Android.Gradle.Manifest;
using UnityEngine;

public class Question
{
    public int Id { get; set; } = -1;
    public string ShortTitle { get; set; } = "Unknown Question";
    public string FullTitle { get; set; } = "No detailed question available.";
    public int NumberOfAnswers { get; set; } = 0;
    public bool AnsweredByPlayer { get; set; } = false;
    public DateTime LastUpdated { get; set; } = DateTime.MinValue;
    public Category Category { get; set; } = null;
    public bool IsSynced { get; set; } = true;

    public Question() {}
    
    public Question( QuestionDto question_dto )
    {
        Id = question_dto.id;
        ShortTitle = question_dto.shortTitle;
        FullTitle = question_dto.fullTitle; ;
        LastUpdated = Utils.ParseDateTime( question_dto.lastUpdated );
    }
    
    public Question(QuestionSave question_save)
    {
        Id = question_save.data.id;
        ShortTitle = question_save.data.shortTitle;
        FullTitle = question_save.data.fullTitle; ;
        LastUpdated = Utils.ParseDateTime( question_save.data.lastUpdated );
        IsSynced = question_save.isSynced;
    }
    
    public Question( int id, int category_id, string short_title, string full_title, string last_updated )
    {
        Id = id;
        ShortTitle = short_title;
        FullTitle = full_title;
        LastUpdated = Utils.ParseDateTime( last_updated );
    }
}
