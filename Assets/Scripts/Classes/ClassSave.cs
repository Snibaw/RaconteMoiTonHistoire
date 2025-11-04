using System;
using System.Collections.Generic;

[Serializable]
public class CategorySave
{
    public CategoryDto data;
    public bool isSynced = true;
}

[Serializable]
public class QuestionSave
{
    public QuestionDto data;
    public bool isSynced = true;
}

[Serializable]
public class AnswerSave
{
    public AnswerDto data;
    public bool isSynced = true;
}

[Serializable]
public class LocalSaveData
{
    public List<CategorySave> categories = new();
    public List<QuestionSave> questions = new();
    public List<AnswerSave> answers = new();
}