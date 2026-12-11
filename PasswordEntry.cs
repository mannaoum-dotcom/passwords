namespace passwords;

public class PasswordEntry
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string ServiceName { get; set; } = string.Empty;
    public string PasswordValue { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}