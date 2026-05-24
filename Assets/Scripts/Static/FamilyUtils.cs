using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public static class FamilyUtils
{
   private static List<Family> families = new List<Family>();
   
   public static List<Family> Families => families;

   public async static Task FetchAll()
   {
      families.Clear();
      
      List<FamilyDto> familyDtos = await ApiUtils.GetAllFamilies();
      if (familyDtos == null || familyDtos.Count == 0)
      {
         Debug.LogWarning("No families returned by API.");
         return;
      }
      
      foreach (FamilyDto familyDto in familyDtos)
      {
         FamilyDto detailedDto = await ApiUtils.GetFamilyDetail(familyDto.id);
         if (detailedDto == null)
         {
            Debug.LogWarning($"Failed to fetch details for family {familyDto.id}");
            continue;
         }

         families.Add(new Family(detailedDto));
      }

      Debug.Log($"Fetched {families.Count} families with details.");
   }
}
