using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Common
{
    public abstract class AuditableEntity :BaseEntity
    {
        //Creation
        public DateTime CreatedAt { get;  set; }
        public string? CreatedBy { get;  set; }

        //Update
        public DateTime? UpdatedAt { get;  set; }
        public string? UpdatedBy { get;  set; }

        //Delete
        public DateTime? DeletedAt { get;  set; }
        public string? DeletedBy { get;  set; }
        public bool IsDeleted { get; set; } // soft delete



        protected void UpdateTimestamp()
        {
            UpdatedAt = DateTime.Now;
        }
    }
}
