using System;

[Serializable]
public class AnswerDto
{
    public int id = -1; //Creation Date
    public int questionId = -1;
    public string allText = "No answer available.";
    public string lastUpdated = DateTime.MinValue.ToString("yyyy-MM-dd'T'HH:mm:sszzz");
    public int userId = -1;
    //Hors DTO
    public string userName = "Unknown Player";
}