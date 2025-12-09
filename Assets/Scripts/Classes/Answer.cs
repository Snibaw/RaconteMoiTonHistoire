using System;

public class Answer
{
    public int Id { get; set; } = -1; // Soon Creation Date
    public string FullText { get; set; } = "No answer available.";
    public int QuestionId { get; set; } = -1;
    public string LastUpdated { get; set; } = DateTime.MinValue.ToString("yyyy-MM-dd'T'HH:mm:sszzz");
    
    //NOT DTO
    public Question Question { get; set; } = null;
    public int UserId { get; set; } = -1;
    public string UserName { get; set; } = "Unknown Player";
    public bool NeedSync { get; set; } = false;
    
    public Answer() {}
    
    public Answer( AnswerDto answer_dto )
    {
        Id = answer_dto.id;
        FullText = answer_dto.allText;
        LastUpdated = answer_dto.lastUpdated;
        QuestionId = answer_dto.questionId;
        UserId = answer_dto.userId;
        UserName = answer_dto.userName;
    }
    
    public Answer( AnswerSave answer_save )
    {
        Id = answer_save.data.id;
        FullText = answer_save.data.allText; ;
        LastUpdated = answer_save.data.lastUpdated;
        NeedSync = answer_save.needSync;
        QuestionId = answer_save.data.questionId;
        UserId = answer_save.data.userId;
        UserName = answer_save.data.userName;
    }

    public AnswerDto ToDto()
    {
        return new AnswerDto()
        {
            id = Id,
            questionId = QuestionId,
            allText = FullText,
            lastUpdated = LastUpdated,
            userId = UserId,
            userName = UserName
        };
    }
}
