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
    public bool IsSynced { get; set; } = true;
    
    public Category() {}

    public Category( CategoryDto category_dto )
    {
        Id = category_dto.id;
        Title = category_dto.title;
        Icon = Utils.Base64ToSprite( category_dto.iconBase64 );
        IconBackgroundColor = Utils.HexToColor( category_dto.iconBackgroundColor );
        PageBackgroundColor = Utils.HexToColor( category_dto.pageBackgroundColor );
        LastUpdated = Utils.ParseDateTime( category_dto.lastUpdated );
    }
    
    public Category(CategorySave category_save)
    {
        Id = category_save.data.id;
        Title = category_save.data.title;
        Icon = Utils.Base64ToSprite( category_save.data.iconBase64 );
        IconBackgroundColor = Utils.HexToColor( category_save.data.iconBackgroundColor );
        PageBackgroundColor = Utils.HexToColor( category_save.data.pageBackgroundColor );
        LastUpdated = Utils.ParseDateTime( category_save.data.lastUpdated );
        IsSynced = category_save.isSynced;
    }
    
    public Category( int id, string title, string icon_base64, string icon_background_color, string page_background_color, string last_updated )
    {
        Id = id;
        Title = title;
        Icon = Utils.Base64ToSprite( icon_base64 );
        IconBackgroundColor = Utils.HexToColor( icon_background_color );
        PageBackgroundColor = Utils.HexToColor( page_background_color );
        LastUpdated = Utils.ParseDateTime( last_updated );
    }
}
