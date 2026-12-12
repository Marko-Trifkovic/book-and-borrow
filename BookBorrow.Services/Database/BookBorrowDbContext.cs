using Microsoft.EntityFrameworkCore;

namespace BookBorrow.Services.Database;

public class BookBorrowDbContext(DbContextOptions<BookBorrowDbContext> options) : DbContext(options)
{
}
