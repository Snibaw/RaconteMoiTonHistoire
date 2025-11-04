using System;

[Serializable]
public class AnswerDto
{
    public int id;
    public int questionId;
    public string allText;
    public string shortText;
    public string lastUpdated;
}