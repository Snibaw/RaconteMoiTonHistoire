using System;
using System.Linq;

public class Question
{
    public int Id { get; set; } = -1;
    public string ShortTitle { get; set; } = "Unknown Question";
    public string FullTitle { get; set; } = "No detailed question available.";
    public int CategoryId { get; set; } = -1;
    public string LastUpdated { get; set; } = DateTime.MinValue.ToString("yyyy-MM-dd'T'HH:mm:sszzz");

    public Category Category { get; set; } = null;

    public bool NeedSync { get; set; } = false;

    public Question() { }

    public Question( QuestionDto question_dto )
    {
        Id = question_dto.id;
        ShortTitle = question_dto.shortTitle;
        FullTitle = question_dto.fullTitle;
        CategoryId = question_dto.categoryId;
        LastUpdated = question_dto.lastUpdated;
    }

    public Question( QuestionSave question_save )
    {
        Id = question_save.data.id;
        ShortTitle = question_save.data.shortTitle;
        FullTitle = question_save.data.fullTitle;
        CategoryId = question_save.data.categoryId;
        LastUpdated = question_save.data.lastUpdated;
        NeedSync = question_save.needSync;
        
    }
    
    public int GetNumberOfAnswers()
    {
        if( !QuestionUtils.QuestionAnswerMap.ContainsKey( this )) return 0;
        
        return QuestionUtils.QuestionAnswerMap[ this ].Count;
    }

    public bool IsAnsweredByPlayer()
    {
        if( !QuestionUtils.QuestionAnswerMap.ContainsKey( this )) return false;
        
        return QuestionUtils.QuestionAnswerMap[ this ].Any( answer => answer.UserId == UserUtils.Player.Id );
    }
}