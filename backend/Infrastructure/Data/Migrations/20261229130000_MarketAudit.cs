using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Infrastructure.Data.Migrations;

[DbContext(typeof(KitobXDbContext))]
[Migration("20261229130000_MarketAudit")]
public class MarketAudit : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        CREATE TABLE market_audit(
          id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
          actor text NOT NULL, action text NOT NULL, target text NOT NULL,
          created timestamptz NOT NULL DEFAULT now());
        CREATE FUNCTION market_listing_event() RETURNS trigger LANGUAGE plpgsql AS $$
        BEGIN
            INSERT INTO marketplace_events(kind,resource) VALUES ('ListingCreated',NEW."Id");
            RETURN NEW;
        END $$;
        DROP TRIGGER created_event ON "BookListings";
        CREATE TRIGGER created_event AFTER INSERT ON "BookListings"
          FOR EACH ROW EXECUTE FUNCTION market_listing_event();
        """);

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("""
        DROP TRIGGER created_event ON "BookListings";
        DROP FUNCTION market_listing_event();
        CREATE TRIGGER created_event AFTER INSERT ON "BookListings"
          FOR EACH ROW EXECUTE FUNCTION marketplace_event('ListingCreated');
        DROP TABLE market_audit;
        """);
}
