namespace Kiki.Domain;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

[PrimaryKey(nameof(Id))]
[Index(nameof(Title))]
public class Todo
{
    [Column("id")]
    public Guid Id { get; } = Guid.CreateVersion7();

    [Column("title")]
    [Required]
    [MaxLength(1024)]
    public string Title { get; set; } = null!;

    [Column("completed")]
    public bool Completed { get; set; }

    [Column("priority")]
    public int Priority { get; set; }
    
    [Column("created_at")]
    public DateTimeOffset CreatedAt { get; } = DateTimeOffset.UtcNow;
    
    [Column("completed_at")]
    public DateTimeOffset? CompletedAt { get; set; }
}