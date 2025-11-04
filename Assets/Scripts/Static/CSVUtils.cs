using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class CSVUtils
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
    
     public static List<Category> GetAllCategories()
     { 
         List<Dictionary<string, string>> rows = Read( Path.Combine( Application.streamingAssetsPath, "RMTH - Catégories.tsv" ) ); 
         
         return rows.Select( row => new Category( int.Parse( row[ "id" ] ),
                 row[ "title" ],
                 row[ "iconBase64" ],
                 row[ "iconBackgroundColor" ],
                 row[ "pageBackgroundColor" ],
                 row[ "lastUpdated" ] ) )
             .ToList();
     }
    
    public static List<Question> GetAllQuestions()
    {
        List<Dictionary<string, string>> rows = Read( Path.Combine( Application.streamingAssetsPath, "RMTH - Questions.tsv" ) );

        return rows.Select( row => new Question( int.Parse( row[ "id" ] ),
                int.Parse( row[ "categoryId" ] ),
                row[ "shortTitle" ],
                row[ "fullTitle" ],
                row[ "lastUpdated" ] ) )
            .ToList();
    }

    public static List<Answer> GetAllAnswers()
    {
        List<Dictionary<string, string>> rows = Read( Path.Combine( Application.streamingAssetsPath, "RMTH - Réponses.tsv" ) );

        return rows.Select( row => new Answer( int.Parse( row[ "id" ] ),
                int.Parse( row[ "questionId" ] ),
                row[ "allText" ],
                row[ "shortText" ],
                row[ "lastUpdated" ] ) )
            .ToList();
    }
}