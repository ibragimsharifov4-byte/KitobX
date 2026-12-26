using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class Reservations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Reservations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ListingId = table.Column<int>(type: "integer", nullable: false),
                    BuyerId = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ClosedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Reason = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservations", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_BuyerId_CreatedAt",
                table: "Reservations",
                columns: new[] { "BuyerId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_ExpiresAt",
                table: "Reservations",
                column: "ExpiresAt",
                filter: "\"ClosedAt\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_ListingId",
                table: "Reservations",
                column: "ListingId",
                unique: true,
                filter: "\"ClosedAt\" IS NULL");
            migrationBuilder.Sql("""
                CREATE EXTENSION IF NOT EXISTS pg_trgm;
                CREATE INDEX ix_book_title_trgm ON "Books" USING gin ("Title" gin_trgm_ops);
                CREATE INDEX ix_book_author_trgm ON "Books" USING gin ("AuthorName" gin_trgm_ops);
                CREATE TABLE marketplace_events (
                    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
                    kind text NOT NULL, resource integer NOT NULL,
                    created timestamptz NOT NULL DEFAULT now(), sent timestamptz, handled timestamptz
                );
                CREATE INDEX ix_events_pending ON marketplace_events(id) WHERE sent IS NULL;
                CREATE FUNCTION marketplace_event() RETURNS trigger LANGUAGE plpgsql AS $$
                BEGIN
                  IF TG_TABLE_NAME = 'Reservations' THEN
                    IF TG_OP = 'INSERT' THEN
                      INSERT INTO marketplace_events(kind,resource) VALUES ('BookReserved',NEW."ListingId");
                    ELSIF OLD."ClosedAt" IS NULL AND NEW."ClosedAt" IS NOT NULL AND NEW."Reason" <> 'handover' THEN
                      INSERT INTO marketplace_events(kind,resource) VALUES (CASE WHEN NEW."Reason"='expired' THEN 'ReservationExpired' ELSE 'Released' END, NEW."ListingId");
                    END IF;
                  ELSIF TG_TABLE_NAME = 'BookListings' THEN
                    IF NEW."Price" < OLD."Price" THEN
                      INSERT INTO marketplace_events(kind,resource) VALUES ('BookPriceChanged',NEW."Id");
                    END IF;
                    IF NEW."Status" <> OLD."Status" AND NEW."Status" IN (0,2,4) THEN
                      INSERT INTO marketplace_events(kind,resource) VALUES (CASE NEW."Status" WHEN 0 THEN 'Released' WHEN 2 THEN 'PurchaseCompleted' ELSE 'ExchangeCompleted' END, NEW."Id");
                    END IF;
                  ELSE
                    INSERT INTO marketplace_events(kind,resource) VALUES (TG_ARGV[0],NEW."Id");
                  END IF;
                  RETURN NEW;
                END $$;
                CREATE TRIGGER hold_event AFTER INSERT OR UPDATE ON "Reservations" FOR EACH ROW EXECUTE FUNCTION marketplace_event();
                CREATE TRIGGER listing_event AFTER UPDATE ON "BookListings" FOR EACH ROW EXECUTE FUNCTION marketplace_event();
                CREATE TRIGGER chat_event AFTER INSERT ON "Messages" FOR EACH ROW EXECUTE FUNCTION marketplace_event('NewMessageCreated');
                CREATE TRIGGER review_event AFTER INSERT ON "Feedbacks" FOR EACH ROW EXECUTE FUNCTION marketplace_event('ReviewCreated');
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP TRIGGER chat_event ON "Messages";
                DROP TRIGGER review_event ON "Feedbacks";
                DROP TRIGGER listing_event ON "BookListings";
                DROP TRIGGER hold_event ON "Reservations";
                DROP FUNCTION marketplace_event();
                DROP TABLE marketplace_events;
                DROP INDEX ix_book_title_trgm, ix_book_author_trgm;
                """);
            migrationBuilder.DropTable(
                name: "Reservations");
        }
    }
}
