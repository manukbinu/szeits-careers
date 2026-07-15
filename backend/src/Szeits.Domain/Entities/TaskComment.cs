using Szeits.Domain.Common;

namespace Szeits.Domain.Entities;

public class TaskComment : BaseEntity
{
    public long TaskItemId { get; set; }
    public TaskItem TaskItem { get; set; } = null!;

    public long AuthorUserId { get; set; }
    public User AuthorUser { get; set; } = null!;

    public string CommentText { get; set; } = null!;

    /// <summary>Ad-hoc, discussion-time attachment — distinct from TaskItem's initial
    /// assignment attachment and from Deliverables.</summary>
    public string? AttachmentFileUrl { get; set; }
    public string? AttachmentFileName { get; set; }
}
