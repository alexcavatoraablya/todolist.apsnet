namespace WebToDoList.Models.Novaposhta;

public class NovaPoshtaResponse<T>
{
    public bool Success { get; set; }

    public List<T> Data { get; set; } = new();

    public List<string> Errors { get; set; } = new();

    public List<string> Warnings { get; set; } = new();

    public List<string> Info { get; set; } = new();

    public List<string> MessageCodes { get; set; } = new();

    public List<string> ErrorCodes { get; set; } = new();

    public List<string> WarningCodes { get; set; } = new();

    public List<string> InfoCodes { get; set; } = new();
}
