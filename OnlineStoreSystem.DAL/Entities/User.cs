namespace OnlineStoreSystem.DAL.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;

        // Link to ASP.NET Identity user Id (ApplicationUser.Id). Nullable for legacy records.
        public string? ApplicationUserId { get; set; }

        public ICollection<Order> Orders { get; set; } = new List<Order>();

    }
}
