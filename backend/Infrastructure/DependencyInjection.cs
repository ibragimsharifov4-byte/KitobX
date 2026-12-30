using Quartz;
using Infrastructure.Jobs;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Services;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<KitobXDbContext>(o => o.UseNpgsql(config.GetConnectionString("Default")));
        services.AddIdentityCore<AppUser>(o => o.User.RequireUniqueEmail = true)
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<KitobXDbContext>()
            .AddDefaultTokenProviders();
        services.Configure<DataProtectionTokenProviderOptions>(o => o.TokenLifespan = TimeSpan.FromMinutes(30));
        services.AddScoped<IAuthService, AuthService>();
        services.AddHttpContextAccessor();
        services.AddScoped<CurrentUser>();
        services.AddScoped<IMediaService, MediaService>();
        services.AddScoped<ICommunityService, CommunityService>();
        services.AddScoped<ICommunityRepository, CommunityRepository>();
        services.AddScoped<IHandoverService, HandoverService>();
        services.AddScoped<IHandoverRepository, HandoverRepository>();

        services.AddScoped<IUserProfileRepository, UserProfileRepository>();
        services.AddScoped<IUserProfileService, UserProfileService>();
        services.AddScoped<IUserAddressRepository, UserAddressRepository>();
        services.AddScoped<IUserAddressService, UserAddressService>();
        services.AddScoped<IUserRatingRepository, UserRatingRepository>();
        services.AddScoped<IUserRatingService, UserRatingService>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IGenreRepository, GenreRepository>();
        services.AddScoped<IGenreService, GenreService>();
        services.AddScoped<IAuthorRepository, AuthorRepository>();
        services.AddScoped<IAuthorService, AuthorService>();
        services.AddScoped<IBookRepository, BookRepository>();
        services.AddScoped<IBookService, BookService>();
        services.AddScoped<IBookAuthorRepository, BookAuthorRepository>();
        services.AddScoped<IBookAuthorService, BookAuthorService>();
        services.AddScoped<IBookListingRepository, BookListingRepository>();
        services.AddScoped<IBookListingService, BookListingService>();
        services.AddScoped<IBookImageRepository, BookImageRepository>();
        services.AddScoped<IBookImageService, BookImageService>();
        services.AddScoped<IBookViewRepository, BookViewRepository>();
        services.AddScoped<IBookViewService, BookViewService>();
        services.AddScoped<IExchangeRequestRepository, ExchangeRequestRepository>();
        services.AddScoped<IExchangeRequestService, ExchangeRequestService>();
        services.AddScoped<IExchangeOfferRepository, ExchangeOfferRepository>();
        services.AddScoped<IExchangeOfferService, ExchangeOfferService>();
        services.AddScoped<IExchangeHistoryRepository, ExchangeHistoryRepository>();
        services.AddScoped<IExchangeHistoryService, ExchangeHistoryService>();
        services.AddScoped<IPurchaseRequestRepository, PurchaseRequestRepository>();
        services.AddScoped<IPurchaseRequestService, PurchaseRequestService>();
        services.AddScoped<ISaleTransactionRepository, SaleTransactionRepository>();
        services.AddScoped<ISaleTransactionService, SaleTransactionService>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IConversationRepository, ConversationRepository>();
        services.AddScoped<IConversationService, ConversationService>();
        services.AddScoped<IConversationParticipantRepository, ConversationParticipantRepository>();
        services.AddScoped<IConversationParticipantService, ConversationParticipantService>();
        services.AddScoped<IMessageRepository, MessageRepository>();
        services.AddScoped<IMessageService, MessageService>();
        services.AddScoped<IMessageAttachmentRepository, MessageAttachmentRepository>();
        services.AddScoped<IMessageAttachmentService, MessageAttachmentService>();
        services.AddScoped<IFavoriteRepository, FavoriteRepository>();
        services.AddScoped<IFavoriteService, FavoriteService>();
        services.AddScoped<IBookLikeRepository, BookLikeRepository>();
        services.AddScoped<IBookLikeService, BookLikeService>();
        services.AddScoped<IReviewRepository, ReviewRepository>();
        services.AddScoped<IReviewService, ReviewService>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<INotificationPreferenceRepository, NotificationPreferenceRepository>();
        services.AddScoped<INotificationPreferenceService, NotificationPreferenceService>();
        services.AddScoped<IReportRepository, ReportRepository>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IModerationActionRepository, ModerationActionRepository>();
        services.AddScoped<IModerationActionService, ModerationActionService>();
        services.AddScoped<IUserBanRepository, UserBanRepository>();
        services.AddScoped<IUserBanService, UserBanService>();
        services.AddScoped<IPromotionPlanRepository, PromotionPlanRepository>();
        services.AddScoped<IPromotionPlanService, PromotionPlanService>();
        services.AddScoped<IPromotionRepository, PromotionRepository>();
        services.AddScoped<IPromotionService, PromotionService>();
        services.AddScoped<IPromotionPaymentRepository, PromotionPaymentRepository>();
        services.AddScoped<IPromotionPaymentService, PromotionPaymentService>();

        services.AddScoped<ReservationService>();
        services.AddScoped<MarketService>();
        services.AddScoped<DiscoveryService>();
        services.AddQuartz(q =>
        {
            q.AddJob<ExpireReservations>(o => o.WithIdentity("expiry"));
            q.AddTrigger(t => t.ForJob("expiry").WithSimpleSchedule(s => s.WithIntervalInMinutes(1).RepeatForever()));
            var job = new JobKey("reminders");
            q.AddJob<ReminderJob>(o => o.WithIdentity(job));
            if (config["RENDER"] == "true" && DateTime.UtcNow.AddHours(5).Hour >= 9)
                q.AddTrigger(t => t.ForJob(job).WithIdentity("startup-reminders").StartNow());
            q.AddTrigger(t => t.ForJob(job).WithIdentity("daily-reminders")
                .WithCronSchedule("0 0 9 * * ?", x => x.InTimeZone(TimeZoneInfo.FindSystemTimeZoneById("Asia/Dushanbe"))
                    .WithMisfireHandlingInstructionFireAndProceed()));
        });
        services.AddQuartzHostedService(o => o.WaitForJobsToComplete = true);
        return services;
    }
}
