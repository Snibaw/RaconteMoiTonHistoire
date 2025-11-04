using System;

[Serializable]
public class QuestionDto
{
    public int id;
    public string shortTitle;
    public string fullTitle;
    public int categoryId;
    public string lastUpdated;
    
    public QuestionDto( int id, int category_id, string short_title, string full_title, string last_updated )
    {
        this.id = id;
        this.categoryId = category_id;
        this.shortTitle = short_title;
        this.fullTitle = full_title;
        this.lastUpdated = last_updated;
    }
}