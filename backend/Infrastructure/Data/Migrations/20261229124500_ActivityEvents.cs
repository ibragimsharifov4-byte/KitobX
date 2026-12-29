using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Infrastructure.Data.Migrations;

[DbContext(typeof(KitobXDbContext))]
[Migration("20261229124500_ActivityEvents")]
public class ActivityEvents : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        CREATE TRIGGER notify_event AFTER INSERT ON "Notifications"
            FOR EACH ROW EXECUTE FUNCTION marketplace_event('NotificationCreated');
        CREATE TRIGGER created_event AFTER INSERT ON "BookListings"
            FOR EACH ROW EXECUTE FUNCTION marketplace_event('ListingCreated');
        CREATE FUNCTION reservation_approved_event() RETURNS trigger LANGUAGE plpgsql AS $$
        BEGIN
            INSERT INTO marketplace_events(kind,resource) VALUES ('ReservationApproved',NEW."ListingId");
            RETURN NEW;
        END $$;
        CREATE TRIGGER approval_event AFTER UPDATE ON "Reservations"
            FOR EACH ROW WHEN (OLD."ApprovedAt" IS NULL AND NEW."ApprovedAt" IS NOT NULL)
            EXECUTE FUNCTION reservation_approved_event();
        """);

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        DROP TRIGGER approval_event ON "Reservations";
        DROP FUNCTION reservation_approved_event();
        DROP TRIGGER created_event ON "BookListings";
        DROP TRIGGER notify_event ON "Notifications";
        """);
}
