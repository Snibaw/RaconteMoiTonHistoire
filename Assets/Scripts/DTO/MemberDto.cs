using System;

[Serializable]
public class MemberDto
{
    public int id = -1;
    public string firstname = "Unknown Firstname";
    public string lastname = "Unknown Lastname";
    public string email = "Unknown Email";
    public int circlesCount = 0;
    public string createdAt = DateTime.MinValue.ToString("yyyy-MM-dd'T'HH:mm:sszzz");
    public string joinedAt = DateTime.MinValue.ToString("yyyy-MM-dd'T'HH:mm:sszzz");
}
