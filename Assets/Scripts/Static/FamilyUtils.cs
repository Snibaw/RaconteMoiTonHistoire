using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public static class FamilyUtils
{
   private static List<Family> families = new List<Family>();

   public static List<Family> Families => families;
   
   public static Family CurrentFamily { get; set; }
   

   public async static Task FetchPlayerFamilies()
   {
      families.Clear();
      
      List<FamilyDto> familyDtos = await ApiUtils.GetPlayerFamilies();
      if (familyDtos == null || familyDtos.Count == 0)
      {
         Debug.LogWarning("No families returned by API.");
         return;
      }
      
      families = familyDtos.ConvertAll(familyDto => new Family(familyDto));
      
      if(CurrentFamily != null) CurrentFamily = families.Find(f => f.Id == CurrentFamily.Id);
      Debug.Log($"Fetched {families.Count} families with details.");

      UserUtils.RefreshUserKnow();
   }

   public async static Task FetchPlayerInvitations()
   {
      List<InvitationDto> invitationDtos = await ApiUtils.GetPlayerInvitations();
   }
   
   public static int GetFamilyIndex(Family family)
   {
      return families.FindIndex(f => f.Id == family.Id);
   }
}
