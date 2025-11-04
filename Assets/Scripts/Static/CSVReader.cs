using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class CSVReader
{
    public static List<Dictionary<string, string>> Read(string file_path)
    {
        List<Dictionary<string, string>> rows = new List<Dictionary<string, string>>();
        string[] lines = File.ReadAllLines(file_path);

        string[] headers = lines[0].Split('\t');

        for (int i = 1; i < lines.Length; i++)
        {
            string[] values = lines[i].Split('\t');
            Dictionary<string, string> row = new Dictionary<string, string>();

            for (int j = 0; j < headers.Length; j++)
                row[headers[j]] = values[j];

            rows.Add(row);
        }
        return rows;
    }
    
     public static List<CategoryDto> GetAllCategories()
     { 
         List<CategoryDto> categoriesDto = new List<CategoryDto>();
         List<Dictionary<string, string>> rows = Read( Path.Combine( Application.streamingAssetsPath, "RMTH - Catégories.tsv" ) ); 
         foreach (Dictionary<string, string> row in rows)
         {
             categoriesDto.Add( new CategoryDto(
                 int.Parse( row[ "id" ] ),
                 row[ "title" ],
                 row[ "iconBase64" ],
                 row[ "iconBackgroundColor" ],
                 row[ "pageBackgroundColor" ],
                 row[ "lastUpdated" ]
             ) );
         }

         return categoriesDto;
     }
    
    public static List<QuestionDto> GetAllQuestions()
    {
        List<QuestionDto> questionsDto = new List<QuestionDto>();
        List<Dictionary<string, string>> rows = Read( Path.Combine( Application.streamingAssetsPath, "RMTH - Questions.tsv" ) ); 
        foreach (Dictionary<string, string> row in rows)
        {
            questionsDto.Add( new QuestionDto(
                int.Parse( row[ "id" ] ),
                int.Parse( row[ "categoryId" ] ),
                row[ "shortTitle" ],
                row[ "fullTitle" ],
                row[ "lastUpdated" ]
            ) );
        }

        return questionsDto;
    }

    public static List<AnswerDto> GetAllAnswers()
    {
        List<AnswerDto> answersDto = new List<AnswerDto>();
        List<Dictionary<string, string>> rows = Read( Path.Combine( Application.streamingAssetsPath, "RMTH - Réponses.tsv" ) );
        foreach (Dictionary<string, string> row in rows)
        {
            answersDto.Add( new AnswerDto(
                int.Parse( row[ "id" ] ),
                int.Parse( row[ "questionId" ] ),
                row[ "allText" ],
                row["shortText" ],
                row[ "lastUpdated" ]
            ) );
        }
        
        return answersDto;
    }
}