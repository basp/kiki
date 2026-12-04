namespace Kiki.Domain;

using System.ComponentModel.DataAnnotations;

public class Todo
{
    public Guid Id { get; init; } = 
        Guid.CreateVersion7();

    [Required]
    [MaxLength(1024)]
    public string Title { get; init; } = 
        string.Empty;

    public bool Completed { get; set; }

    public int Priority { get; set; }
    
    public DateTimeOffset CreatedAt { get; init; } = 
        DateTimeOffset.UtcNow;
    
    public DateTimeOffset? CompletedAt { get; set; }
}