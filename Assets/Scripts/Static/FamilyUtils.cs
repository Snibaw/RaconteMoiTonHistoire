using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public static class FamilyUtils
{
   private static List<Family> families = new List<Family>();

   public static List<Family> Families => families;
   
   private static List<Invitation> invitations = new List<Invitation>();

   public static List<Invitation> Invitations => invitations;
   
   public static Family CurrentFamily { get; set; }
   

   public async static Task FetchPlayerFamilies()
   {
      families.Clear();
      
      FamiliesResponse response = await ApiUtils.GetPlayerFamilies();
      List<FamilyDto> familyDtos = response.data;
      if (familyDtos == null || familyDtos.Count == 0)
      {
         Debug.Log("No families returned by API.");
         return;
      }
      
      families = familyDtos.ConvertAll(familyDto => new Family(familyDto));
      
      if(CurrentFamily != null) CurrentFamily = families.Find(f => f.Id == CurrentFamily.Id);
      Debug.Log($"Fetched {families.Count} families with details.");

      UserUtils.RefreshUserKnow();
   }

   public async static Task FetchIncomingPlayerInvitations()
   {
      invitations.Clear();
      
      InvitationsResponse response = await ApiUtils.GetIncomingPlayerInvitations();
      if (response is not {success: true})
      {
         Debug.Log("No incoming invitations returned by API.");
         return;
      }
      
      invitations = response.incoming.ConvertAll(invitationDto => new Invitation(invitationDto));
      
      Debug.Log($"Fetched {invitations.Count} incoming invitations with details.");
   }
   
   public static int GetFamilyIndex(Family family)
   {
      return families.FindIndex(f => f.Id == family.Id);
   }
}
