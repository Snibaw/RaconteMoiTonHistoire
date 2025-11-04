using System;

[Serializable]
public class AnswerDto
{
    public int id;
    public int questionId;
    public string allText;
    public string shortText;
    public string lastUpdated;
    
    public AnswerDto( int id, int question_id, string all_text, string short_text, string last_updated )
    {
        this.id = id;
        this.questionId = question_id;
        this.allText = all_text;
        this.shortText = short_text;
        this.lastUpdated = last_updated;
    }
}