namespace CloudStorage.Models;

public class StorageFile
{
    public int file_id {get; set;}
    public int user_id {get; set;}
    public int folder_id {get; set;}
    public string file_name {get; set;}
    public string file_type {get; set;}
    public int file_size {get; set;}
    public DateTime created_at {get; set;}
    public bool is_deleted {get; set;}
    public DateTime deleted_at {get; set;}
    
}