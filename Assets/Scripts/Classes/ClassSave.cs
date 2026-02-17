using System;
using System.Collections.Generic;

[ Serializable ]
public class ClassSave
{
    public bool needSync = false;
}

[Serializable]
public class CategorySave : ClassSave
{
    public CategoryDto data;
}

[Serializable]
public class QuestionSave : ClassSave
{
    public QuestionDto data;
}

[Serializable]
public class AnswerSave : ClassSave
{
    public AnswerDto data;
}

[Serializable]
public class FamilySave : ClassSave
{
    public FamilyDto data;
}

[Serializable]
public class LocalSaveData
{
    public List<CategorySave> categories = new();
    public List<QuestionSave> questions = new();
    public List<AnswerSave> answers = new();
}