using InnoclinicOffices.Domain.Common;

namespace InnoclinicOffices.Domain.Entities
{
    public class Office : BaseEntity
    {
        public string Address { get; set; }
        public bool Status { get; set; } = true;
        public string PhoneNumber { get; set; }
        public Guid Id { get; set; }
        public DateTimeOffset CreateDateTime { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? UpdateDateTime { get; set; }
        public DateTimeOffset? DeleteDateTime { get; set; }
        public Guid UserId { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
