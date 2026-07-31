using System;
using System.Linq;
using UnityEngine;

public class Category
{
    public int Id { get; set; } = -1;
    public string Title { get; set; } = "Unknown Category";
    public Sprite Icon { get; set; } = null;
    public Color IconBackgroundColor { get; set; } = Color.white;
    public Color PageBackgroundColor { get; set; } = Color.white;
    public string LastUpdated { get; set; } = DateTime.MinValue.ToString("yyyy-MM-dd'T'HH:mm:sszzz");
    
    // Not DTO
    public int NumberOfQuestions { get; set; } = 0;
    
    public bool IsSynced { get; set; } = true;
    
    public Category() {}

    public Category( CategoryDto category_dto )
    {
        Id = category_dto.id;
        Title = category_dto.title;
        Icon = Utils.Base64ToSprite( category_dto.name );
        IconBackgroundColor = Utils.HexToColor( category_dto.iconBackgroundColor );
        PageBackgroundColor = Utils.HexToColor( category_dto.pageBackgroundColor );
        LastUpdated = category_dto.lastUpdated;
    }
    
    public Category(CategorySave category_save)
    {
        Id = category_save.data.id;
        Title = category_save.data.title;
        Icon = Utils.Base64ToSprite( category_save.data.name );
        IconBackgroundColor = Utils.HexToColor( category_save.data.iconBackgroundColor );
        PageBackgroundColor = Utils.HexToColor( category_save.data.pageBackgroundColor );
        LastUpdated = category_save.data.lastUpdated;
        IsSynced = category_save.needSync;
    }

    public int GetNumberOfQuestionsAnsweredByPlayer()
    {
        if( !QuestionUtils.CategoryQuestionMap.ContainsKey( this )) return 0;
        
        return QuestionUtils.CategoryQuestionMap[this].Count( question => question.IsAnsweredByPlayer() );
    }

}