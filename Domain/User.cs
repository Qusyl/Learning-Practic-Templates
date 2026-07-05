namespace Domain
{
    public class User
    {
        public Guid Id { get; set; }    

        public  string Email { get; set; }

        public  string HashedPassword { get; set; }

        public   string Name { get; set; }

        public ICollection<Room> Rooms { get; private set; } = new List<Room>();

        public User(string name, string email, string hashedPassword)
        {
            Id = Guid.NewGuid();
            Name = name;
            Email = email;
            HashedPassword = hashedPassword;
        }
        public User() { }

        public override bool Equals(object? obj)
        {
            return obj is User user && user.Id == Id;
        }
        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}
