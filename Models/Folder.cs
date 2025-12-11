namespace CloudStorage.Models;

public class Folder
{
    public int folder_id {get; set;}
    public int user_id {get; set;}
    public int parent_folder_id {get; set;}
    public string folder_name {get; set;}
    public DateTime created_at {get; set;}
    public DateTime updated_at {get; set;}
    
}