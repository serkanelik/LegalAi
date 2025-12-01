using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LegalAi.Domain.Models
{
    public class GeneratedDocument
    {
        public Guid Id { get; set; }
        public Guid? TemplateId { get; set; }
        public Guid? OrgId { get; set; }
        public Guid? CreatedByUserId { get; set; }
        public string? Status { get; set; } = "Draft";
        public string? InputDataJson { get; set; }
        public string? OutputText { get; set; }
        public string? StoragePath { get; set; }
        public int Version { get; set; } = 1;
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? UpdatedAt { get; set; }
    }
}
