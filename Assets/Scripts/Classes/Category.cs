using System;
using System.Collections.Generic;
using Unity.Android.Gradle.Manifest;
using UnityEngine;

public class Category
{
    public int Id { get; set; } = -1;
    public string Title { get; set; } = "Unknown Category";
    public Sprite Icon { get; set; } = null;
    public Color IconBackgroundColor { get; set; } = Color.white;
    public Color PageBackgroundColor { get; set; } = Color.white;
    public DateTime LastUpdated { get; set; } = DateTime.MinValue;
    
    // Not DTO
    public int NumberOfQuestions { get; set; } = 0;
    public int NumberOfQuestionsAnsweredByPlayer { get; set; } = 0;
    
    public Category() {}
    
    public Category( CategorySo category_so)
    {
        Id = category_so.ID;
        Title = category_so.Title;
        Icon = category_so.Icon;
        IconBackgroundColor = category_so.Color;
        PageBackgroundColor = category_so.BackgroundColor;
        LastUpdated = DateTime.Now;
    }

    public Category( CategoryDto category_dto )
    {
        Id = category_dto.id;
        Title = category_dto.title;
        Icon = Utils.Base64ToSprite( category_dto.iconBase64 );
        IconBackgroundColor = Utils.HexToColor( category_dto.iconBackgroundColor );
        PageBackgroundColor = Utils.HexToColor( category_dto.pageBackgroundColor );
        LastUpdated = DateTime.Parse( category_dto.lastUpdated );
    }
}
