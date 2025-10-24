namespace lab10.Models
{
    // Partial class to add soft-delete helper methods without conflicting with generated IsDeleted
    public partial class Enrollment
    {
        // Remove duplicate IsDeleted property (generated model already has Nullable<bool> IsDeleted)
        // Provide helper methods similar to Student/Course partials
        public bool GetIsDeleted()
        {
            return this.IsDeleted ?? false;
        }

        public void SetIsDeleted(bool value)
        {
            this.IsDeleted = value;
        }
    }
}
