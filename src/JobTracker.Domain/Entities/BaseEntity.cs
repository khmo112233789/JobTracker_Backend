using System;
using System.Collections.Generic;
using System.Text;

namespace JobTracker.Domain.Entities
{
    public abstract class BaseEntity
    {
        public Guid Id { get; protected set; } = Guid.NewGuid();
        public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; protected set;} = DateTime.UtcNow;
        public bool IsDeleted { get; protected set; } = false;

       
        protected void MarkAsUpdated()
        {
            UpdatedAt = DateTime.UtcNow;
        }

        public void MarkAsDeleted()
        {
            if (IsDeleted)
                throw new InvalidOperationException("Entity is already deleted.");

            IsDeleted = true;
            MarkAsUpdated();
        }

        public void Restore()
        {
            if (!IsDeleted)
                throw new InvalidOperationException("Entity is not deleted.");

            IsDeleted = false;
            MarkAsUpdated();
        }
    }
}
