using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    async void Start()
    {
        // List<CategoryDto> categories = await ApiClient.GetAllCategories();
        //
        // if (categories != null)
        // {
        //     Debug.Log($"✅ {categories.Count} catégories chargées !");
        //
        //     foreach( var cat in categories )
        //     {
        //         Debug.Log( $"- {cat.id}: {cat.title} : {cat.iconBase64} : {cat.iconBackgroundColor} : {cat.pageBackgroundColor} : {cat.lastUpdated}" );
        //     }
        // }
        //
        // List<QuestionDto> questions = await ApiClient.GetAllQuestions();
        // if (questions != null)
        // {
        //     Debug.Log($"✅ {questions.Count} questions chargées !");
        //
        //     foreach( var ques in questions )
        //     {
        //         Debug.Log( $"- {ques.id}: {ques.shortTitle} : {ques.fullTitle} : {ques.categoryId} : {ques.lastUpdated}" );
        //     }
        // }
        //
        // List<AnswerDto> answers = await ApiClient.GetAllAnswers();
        // if (answers != null)
        // {
        //     Debug.Log($"✅ {answers.Count} réponses chargées !");
        //
        //     foreach( var ans in answers )
        //     {
        //         Debug.Log( $"- {ans.id}: {ans.allText} : {ans.questionId} : {ans.lastUpdated} : {ans.shortText}" );
        //     }
        // }
        await QuestionUtils.RefreshAll();
        ScreensManager.Instance.Init();
    }
}
