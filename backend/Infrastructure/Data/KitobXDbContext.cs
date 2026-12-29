using Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class KitobXDbContext(DbContextOptions<KitobXDbContext> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<PriceChange> PriceChanges => Set<PriceChange>();
    public DbSet<PriceOffer> PriceOffers => Set<PriceOffer>();
    public DbSet<SavedSearch> SavedSearches => Set<SavedSearch>();
    public DbSet<ExchangeVote> ExchangeVotes => Set<ExchangeVote>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<SiteVisit> SiteVisits { get; set; }
    public DbSet<Handover> Handovers { get; set; }
    public DbSet<Feedback> Feedbacks { get; set; }
    public DbSet<Wish> Wishes { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<PriceChange>().HasIndex(x => new { x.ListingId, x.ChangedAt });
        builder.Entity<PriceOffer>().HasIndex(x => new { x.ListingId, x.BuyerId, x.Status });
        builder.Entity<SavedSearch>().HasIndex(x => new { x.UserId, x.SellerId }).IsUnique();
        builder.Entity<ExchangeVote>().HasIndex(x => new { x.Cycle, x.UserId }).IsUnique();
        builder.ApplyConfigurationsFromAssembly(typeof(KitobXDbContext).Assembly);
        builder.Entity<SiteVisit>().HasKey(x => new { x.Day, x.Visitor });
        builder.Entity<Handover>().HasIndex(x => x.ListingId).IsUnique();
        builder.Entity<Feedback>().HasIndex(x => new { x.HandoverId, x.AuthorId }).IsUnique();
        builder.Entity<Wish>().HasIndex(x => new { x.UserId, x.Title }).IsUnique();
    }

    public DbSet<UserProfile> UserProfiles { get; set; }
    public DbSet<UserAddress> UserAddresss { get; set; }
    public DbSet<UserRating> UserRatings { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Genre> Genres { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<BookAuthor> BookAuthors { get; set; }
    public DbSet<BookListing> BookListings { get; set; }
    public DbSet<BookImage> BookImages { get; set; }
    public DbSet<BookView> BookViews { get; set; }
    public DbSet<ExchangeRequest> ExchangeRequests { get; set; }
    public DbSet<ExchangeOffer> ExchangeOffers { get; set; }
    public DbSet<ExchangeHistory> ExchangeHistories { get; set; }
    public DbSet<PurchaseRequest> PurchaseRequests { get; set; }
    public DbSet<SaleTransaction> SaleTransactions { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Conversation> Conversations { get; set; }
    public DbSet<ConversationParticipant> ConversationParticipants { get; set; }
    public DbSet<Message> Messages { get; set; }
    public DbSet<MessageAttachment> MessageAttachments { get; set; }
    public DbSet<Favorite> Favorites { get; set; }
    public DbSet<BookLike> BookLikes { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<NotificationPreference> NotificationPreferences { get; set; }
    public DbSet<Report> Reports { get; set; }
    public DbSet<ModerationAction> ModerationActions { get; set; }
    public DbSet<UserBan> UserBans { get; set; }
    public DbSet<PromotionPlan> PromotionPlans { get; set; }
    public DbSet<Promotion> Promotions { get; set; }
    public DbSet<PromotionPayment> PromotionPayments { get; set; }
}
