using System.ComponentModel.DataAnnotations;
using BookBorrow.Model.Enums;

namespace BookBorrow.Services.Database;

public class User
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string FirstName { get; set; } = null!;

    [MaxLength(100)]
    public string LastName { get; set; } = null!;

    [MaxLength(50)]
    public string Username { get; set; } = null!;

    [MaxLength(150)]
    public string Email { get; set; } = null!;

    [MaxLength(30)]
    public string? PhoneNumber { get; set; }

    public int CityId { get; set; }
    public City City { get; set; } = null!;

    [MaxLength(100)]
    public string PasswordHash { get; set; } = null!;

    public byte[]? Image { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = [];
}

public class Book
{
    public int Id { get; set; }

    [MaxLength(200)]
    public string Title { get; set; } = null!;

    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;

    public int PublisherId { get; set; }
    public Publisher Publisher { get; set; } = null!;

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public int PublicationYear { get; set; }

    [MaxLength(2000)]
    public string? Description { get; set; }

    public byte[]? CoverImage { get; set; }

    public ICollection<BookCopy> Copies { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];
}

public class BookCopy
{
    public int Id { get; set; }

    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    [MaxLength(20)]
    public string InventoryCode { get; set; } = null!;

    public BookCopyStatus Status { get; set; }
}

// Primjerak se dodjeljuje tek pri odobravanju, zato je BookCopyId nullable.
public class Loan
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    public int? BookCopyId { get; set; }
    public BookCopy? BookCopy { get; set; }

    public LoanStatus Status { get; set; }
    public DateTime RequestedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime? BorrowedAt { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? ReturnedAt { get; set; }

    [MaxLength(500)]
    public string? RejectionReason { get; set; }

    public ICollection<LoanStatusHistory> StatusHistory { get; set; } = [];
}

public class LoanStatusHistory
{
    public int Id { get; set; }

    public int LoanId { get; set; }
    public Loan Loan { get; set; } = null!;

    public LoanStatus? FromStatus { get; set; }
    public LoanStatus ToStatus { get; set; }

    public int ChangedByUserId { get; set; }
    public User ChangedByUser { get; set; } = null!;

    public DateTime ChangedAt { get; set; }

    [MaxLength(500)]
    public string? Reason { get; set; }
}

// Primjerak se veže za rezervaciju tek kad korisnik dobije obavijest (status Notified).
public class Reservation
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    public int? BookCopyId { get; set; }
    public BookCopy? BookCopy { get; set; }

    public ReservationStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? NotifiedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
}

public class Review
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    public int Rating { get; set; }

    [MaxLength(1000)]
    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; }
}

public class WishlistItem
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    public DateTime AddedAt { get; set; }
}

public class Notification
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    [MaxLength(200)]
    public string Title { get; set; } = null!;

    [MaxLength(1000)]
    public string Body { get; set; } = null!;

    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class News
{
    public int Id { get; set; }

    [MaxLength(200)]
    public string Title { get; set; } = null!;

    [MaxLength(4000)]
    public string Body { get; set; } = null!;

    public byte[]? Image { get; set; }
    public DateTime PublishedAt { get; set; }

    public int AuthorUserId { get; set; }
    public User AuthorUser { get; set; } = null!;
}

public class ChatSession
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    [MaxLength(200)]
    public string Title { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public ICollection<ChatMessage> Messages { get; set; } = [];
}

public class ChatMessage
{
    public int Id { get; set; }

    public int ChatSessionId { get; set; }
    public ChatSession ChatSession { get; set; } = null!;

    public ChatMessageRole Role { get; set; }

    [MaxLength(8000)]
    public string Content { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
}

public class RevokedToken
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    [MaxLength(100)]
    public string Jti { get; set; } = null!;

    public DateTime ExpiresAt { get; set; }
}

public class PasswordResetToken
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    [MaxLength(100)]
    public string TokenHash { get; set; } = null!;

    public DateTime ExpiresAt { get; set; }
    public DateTime? UsedAt { get; set; }
}
