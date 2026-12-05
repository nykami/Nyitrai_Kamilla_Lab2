using Microsoft.EntityFrameworkCore;

public class Nyitrai_Kamilla_Lab2Context(DbContextOptions<Nyitrai_Kamilla_Lab2Context> options) : DbContext(options)
{
    public DbSet<Nyitrai_Kamilla_Lab2.Models.Book> Book { get; set; } = default!;
    public DbSet<Nyitrai_Kamilla_Lab2.Models.Publisher> Publisher { get; set; } = default!;
    public DbSet<Nyitrai_Kamilla_Lab2.Models.Author> Author { get; set; } = default!;
    public DbSet<Nyitrai_Kamilla_Lab2.Models.Category> Category { get; set; } = default!;
}
