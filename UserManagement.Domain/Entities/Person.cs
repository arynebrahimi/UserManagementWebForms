namespace UserManagement.Domain.Entities
{
    public class Person : IEntity
    {
        public int Id { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }
    }
}