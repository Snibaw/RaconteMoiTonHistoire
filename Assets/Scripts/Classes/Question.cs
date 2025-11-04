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

    public Question() {}

    public Question( QuestionSo question_so)
    {
        Id = question_so.ID;
        ShortTitle = question_so.ShortText;
        FullTitle = question_so.FullText;
        Category = QuestionUtils.Categories[question_so.CategorySo.ID];
        LastUpdated = DateTime.Now;
    }
    
    public Question( QuestionDto question_dto )
    {
        Id = question_dto.id;
        ShortTitle = question_dto.shortTitle;
        FullTitle = question_dto.fullTitle; ;
        LastUpdated = DateTime.Parse( question_dto.lastUpdated );
    }
}
