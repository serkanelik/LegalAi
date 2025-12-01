using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LegalAi.Domain.Models
{
    public class DocumentTemplate
    {
        public Guid Id { get; set; }
        public Guid? OrgId { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? TemplateType { get; set; }
        public string? Content { get; set; } // markdown / mustache
        public string? SchemaJson { get; set; }
        public Guid? CreatedByUserId { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}
