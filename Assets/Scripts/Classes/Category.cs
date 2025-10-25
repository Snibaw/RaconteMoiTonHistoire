using System;
using System.Collections.Generic;
using Unity.Android.Gradle.Manifest;
using UnityEngine;

public class Category
{
    public int Id { get; set; } = -1;
    public int Order { get; set; } = -1;
    public string Title { get; set; } = "Unknown Category";
    public Sprite Icon { get; set; } = null;
    public Color IconBackgroundColor { get; set; } = Color.white;
    public Color PageBackgroundColor { get; set; } = Color.white;
    public int NumberOfQuestions { get; set; } = 0;
    public int NumberOfQuestionsAnsweredByPlayer { get; set; } = 0;
    public DateTime LastUpdated { get; set; } = DateTime.MinValue;
    
    public Category() {}
    
    public Category( CategorySo category_so)
    {
        Id = category_so.ID;
        Order = category_so.ID;
        Title = category_so.Title;
        Icon = category_so.Icon;
        IconBackgroundColor = category_so.Color;
        PageBackgroundColor = category_so.BackgroundColor;
        LastUpdated = DateTime.Now;
    }
}
