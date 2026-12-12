using System.ComponentModel.DataAnnotations;

namespace BookBorrow.Services.Database;

public class Country
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = null!;

    public ICollection<City> Cities { get; set; } = [];
}

public class City
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = null!;

    public int CountryId { get; set; }
    public Country Country { get; set; } = null!;
}

public class Category
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = null!;
}

public class Author
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string FirstName { get; set; } = null!;

    [MaxLength(100)]
    public string LastName { get; set; } = null!;
}

public class Publisher
{
    public int Id { get; set; }

    [MaxLength(150)]
    public string Name { get; set; } = null!;
}

public class Role
{
    public int Id { get; set; }

    [MaxLength(50)]
    public string Name { get; set; } = null!;

    public ICollection<UserRole> UserRoles { get; set; } = [];
}

public class UserRole
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;
}
