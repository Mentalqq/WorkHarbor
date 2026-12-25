using Microsoft.EntityFrameworkCore;

namespace WorkHarbor.SharedKernel.Persistence.Tests;

public class BaseEntityStampingTests
{
    private static readonly DateTime Now = new(2026, 3, 4, 5, 6, 7, DateTimeKind.Utc);

    [Fact]
    public void StampBaseEntities_Added_SetsCreatedAtOnly()
    {
        using var db = new NotesDbContext();
        var note = new Note("a", new Author("Ann"));
        db.Add(note);

        db.ChangeTracker.StampBaseEntities(Now);

        Assert.Equal(Now, note.CreatedAt);
        Assert.Null(note.UpdatedAt);
        Assert.Null(note.DeletedAt);
    }

    [Fact]
    public void StampBaseEntities_Changed_SetsUpdatedAt()
    {
        using var db = new NotesDbContext();
        var note = new Note("a", new Author("Ann"));
        db.Attach(note);
        note.Text = "b";

        db.ChangeTracker.StampBaseEntities(Now);

        Assert.Equal(Now, note.UpdatedAt);
        Assert.Equal(default, note.CreatedAt);
    }

    [Fact]
    public void StampBaseEntities_Unchanged_LeavesUpdatedAtNull()
    {
        using var db = new NotesDbContext();
        var note = new Note("a", new Author("Ann"));
        db.Attach(note);

        db.ChangeTracker.StampBaseEntities(Now);

        Assert.Null(note.UpdatedAt);
    }

    [Fact]
    public void StampBaseEntities_OwnedValueReplacedInPlace_SetsUpdatedAtOnTheOwner()
    {
        using var db = new NotesDbContext();
        var note = new Note("a", new Author("Ann"));
        db.Attach(note);
        note.Author.Name = "Bob";

        db.ChangeTracker.StampBaseEntities(Now);

        Assert.Equal(Now, note.UpdatedAt);
    }

    [Fact]
    public void StampBaseEntities_Deleted_BecomesASoftDeleteThatKeepsOwnedValues()
    {
        using var db = new NotesDbContext();
        var note = new Note("a", new Author("Ann"));
        db.Attach(note);
        db.Remove(note);

        db.ChangeTracker.StampBaseEntities(Now);

        Assert.Equal(EntityState.Modified, db.Entry(note).State);
        Assert.Equal(EntityState.Unchanged, db.Entry(note).Reference(n => n.Author).TargetEntry?.State);
        Assert.Equal(Now, note.DeletedAt);
        Assert.Equal(Now, note.UpdatedAt);
    }

    private sealed class Author(string name)
    {
        public string Name { get; set; } = name;
    }

    private sealed class Note : BaseEntity
    {
        private Note(string text)
        {
            Text = text;
            Author = new Author(text);
        }

        public Note(string text, Author author)
        {
            Text = text;
            Author = author;
        }

        public string Text { get; set; }

        public Author Author { get; private set; }
    }

    // The provider is configured only so the change tracker can be built; nothing connects.
    private sealed class NotesDbContext() : DbContext(new DbContextOptionsBuilder().UseNpgsql("Host=unused").Options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder) =>
            modelBuilder.Entity<Note>().OwnsOne(note => note.Author);
    }
}
