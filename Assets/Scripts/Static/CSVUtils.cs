using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class CSVUtils
{
    public static List<Dictionary<string, string>> Read( string file_path )
    {
        List<Dictionary<string, string>> rows = new List<Dictionary<string, string>>();
        string[] lines = File.ReadAllLines( file_path );

        string[] headers = lines[ 0 ].Split( '\t' );

        for( int i = 1; i < lines.Length; i++ )
        {
            string[] values = lines[ i ].Split( '\t' );
            Dictionary<string, string> row = new Dictionary<string, string>();

            for( int j = 0; j < headers.Length; j++ )
                row[ headers[ j ] ] = values[ j ];

            rows.Add( row );
        }

        return rows;
    }

    public static List<CategoryDto> GetAllCategoriesDto()
    {
        List<Dictionary<string, string>> rows = Read( Path.Combine( Application.streamingAssetsPath, "RMTH - Catégories.tsv" ) );

        return rows.Select( row => new CategoryDto()
        {
            id = int.Parse( row[ "id" ] ),
            title = row[ "title" ],
            iconBase64 = row[ "iconBase64" ],
            iconBackgroundColor = row[ "iconBackgroundColor" ],
            pageBackgroundColor = row[ "pageBackgroundColor" ],
            lastUpdated = row[ "lastUpdated" ]
        } ).ToList();
    }

    public static List<QuestionDto> GetAllQuestionsDto()
    {
        List<Dictionary<string, string>> rows = Read( Path.Combine( Application.streamingAssetsPath, "RMTH - Questions.tsv" ) );

        return rows.Select( row => new QuestionDto()
        {
            id = int.Parse( row[ "id" ] ),
            shortTitle = row[ "shortTitle" ],
            fullTitle = row[ "fullTitle" ],
            categoryId = int.Parse( row[ "categoryId" ] ),
            lastUpdated = row[ "lastUpdated" ]
        } ).ToList();
    }

    public static List<AnswerDto> GetAllAnswersDto()
    {
        List<Dictionary<string, string>> rows = Read( Path.Combine( Application.streamingAssetsPath, "RMTH - Réponses.tsv" ) );

        return rows.Select( row => new AnswerDto()
        {
            id = int.Parse( row[ "id" ] ),
            questionId = int.Parse( row[ "questionId" ] ),
            allText = row[ "allText" ],
            shortText = row[ "shortText" ],
            lastUpdated = row[ "lastUpdated" ]
        } ).ToList();
    }
}