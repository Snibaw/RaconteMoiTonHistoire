using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    async void Start()
    {
        List<CategoryDto> categories = await ApiClient.GetAllCategories();

        if (categories != null)
        {
            Debug.Log($"✅ {categories.Count} catégories chargées !");

            foreach( var cat in categories )
            {
                Debug.Log( $"- {cat.id}: {cat.title} : {cat.iconBase64} : {cat.iconBackgroundColor} : {cat.pageBackgroundColor} : {cat.lastUpdated}" );
            }
        }
        QuestionUtils.Init();
        ScreensManager.Instance.Init();
    }
}
