using InnoclinicOffices.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace InnoclinicOffices.Domain.Entities
{
    public class Office : BaseEntity
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public bool Status { get; set; } = true;
    }
}
