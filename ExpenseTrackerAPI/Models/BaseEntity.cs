namespace ExpenseTrackerAPI.Models
{
    public  abstract class BaseEntity
    {
        protected BaseEntity() {
            Id = Guid.NewGuid();
            Created = DateTime.Now;
            Updated = DateTime.Now;
        }
        public Guid Id { get; set; }
        public DateTime Created { get; set; }
        public DateTime Updated { get; set; }
    }
}
