using System;

[ Serializable ]
public class CategoryDto
{
    public int id;
    public string title;
    public string iconBase64;
    public string iconBackgroundColor;
    public string pageBackgroundColor;
    public string lastUpdated;

    public CategoryDto( int id, string title, string icon_base64, string icon_background_color, string page_background_color, string last_updated )
    {
        this.id = id;
        this.title = title;
        this.iconBase64 = icon_base64;
        this.iconBackgroundColor = icon_background_color;
        this.pageBackgroundColor = page_background_color;
        this.lastUpdated = last_updated;
    }
}