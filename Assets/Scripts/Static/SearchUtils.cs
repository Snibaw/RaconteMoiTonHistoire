using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class SearchUtils
{
    public static List<Category> SearchCategories(string query, int max_results)
    {
        List<Category> results = new List<Category>();
        foreach (var category in QuestionUtils.Categories.Values)
        {
            if (category.Title.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                results.Add(category);
                if (results.Count >= max_results)
                    break;
            }
        }
        return results;
    }
    
    public static List<Question> SearchQuestions(string query, int max_results)
    {
        List<Question> results = new List<Question>();
        foreach (var question in QuestionUtils.Questions.Values)
        {
            if (question.ShortTitle.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                question.FullTitle.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                results.Add(question);
                if (results.Count >= max_results)
                    break;
            }
        }
        return results;
    }
    
    public static List<Answer> SearchAnswers(string query, int max_results)
    {
        List<Answer> results = new List<Answer>();
        foreach (var answer in QuestionUtils.Answers.Values)
        {
            if (answer.FullText.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                answer.Question.ShortTitle.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                results.Add(answer);
                if (results.Count >= max_results)
                    break;
            }
        }
        return results;
    }
}