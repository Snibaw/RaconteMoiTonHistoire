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
public class UserSave : ClassSave
{
    public UserDto data;
}

[Serializable]
public class LocalSaveData
{
    public List<CategorySave> categories = new List<CategorySave>();
    public List<QuestionSave> questions = new List<QuestionSave>();
    public List<AnswerSave> answers = new List<AnswerSave>();
    public List<FamilySave> families = new List<FamilySave>();
    public UserSave user = new UserSave();
}