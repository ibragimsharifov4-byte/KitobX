using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class BookLikeConfiguration : IEntityTypeConfiguration<BookLike>
{
    public void Configure(EntityTypeBuilder<BookLike> builder) =>
        builder.HasIndex(x => new { x.UserId, x.BookId }).IsUnique();
}

public class FavoriteConfiguration : IEntityTypeConfiguration<Favorite>
{
    public void Configure(EntityTypeBuilder<Favorite> builder) =>
        builder.HasIndex(x => new { x.UserId, x.BookListingId }).IsUnique();
}

public class ConversationParticipantConfiguration : IEntityTypeConfiguration<ConversationParticipant>
{
    public void Configure(EntityTypeBuilder<ConversationParticipant> builder) =>
        builder.HasIndex(x => new { x.ConversationId, x.UserId }).IsUnique();
}

public class BookAuthorConfiguration : IEntityTypeConfiguration<BookAuthor>
{
    public void Configure(EntityTypeBuilder<BookAuthor> builder) =>
        builder.HasIndex(x => new { x.BookId, x.AuthorId }).IsUnique();
}

public class UserRatingConfiguration : IEntityTypeConfiguration<UserRating>
{
    public void Configure(EntityTypeBuilder<UserRating> builder) =>
        builder.HasIndex(x => new { x.RaterId, x.UserId }).IsUnique();
}

public class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
{
    public void Configure(EntityTypeBuilder<UserProfile> builder) =>
        builder.HasIndex(x => x.UserId).IsUnique();
}

public class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder) =>
        builder.HasIndex(m => new { m.ConversationId, m.Id });
}
