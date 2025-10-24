namespace lab10.Models
{
    using System;
    using System.Collections.Generic;

    // Partial class to add soft-delete helper methods using generated Nullable<bool> IsDeleted
    public partial class Course
    {
        // Return true if IsDeleted is true, false if false or null
        public bool GetIsDeleted()
        {
            return this.IsDeleted ?? false;
        }

        // Set the generated IsDeleted so EF will persist it
        public void SetIsDeleted(bool value)
        {
            this.IsDeleted = value;
        }
    }
}
