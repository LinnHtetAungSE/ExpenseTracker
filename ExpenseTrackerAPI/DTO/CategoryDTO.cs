using ExpenseTrackerAPI.Models;

namespace ExpenseTrackerAPI.DTO
{
    public class CategoryDTO
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public required string Color { get; set; }
        public DateTime Created {  get; set; }
        public DateTime Updated { get;  set; }
    }
    
    public class CategoryIncludeDTO
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
        public required string Color { get; set; }
    }

    public class CategoryCreateDTO
    {
        public required Guid UserId { get; set; }
        public required string  Name { get; set; }
        public required string Color { get; set; }
    }

    public class CategoryUpdateDTO
    {
        public Guid? Id { get; set; }
        public string? Name { get; set; }
        public string? Color { get; set; }
    }
}
