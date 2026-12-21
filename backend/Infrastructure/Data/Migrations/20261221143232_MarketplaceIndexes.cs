using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class MarketplaceIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF EXISTS (SELECT 1 FROM "BookLikes" GROUP BY "UserId", "BookId" HAVING count(*) > 1)
                       OR EXISTS (SELECT 1 FROM "Favorites" GROUP BY "UserId", "BookListingId" HAVING count(*) > 1)
                       OR EXISTS (SELECT 1 FROM "ConversationParticipants" GROUP BY "ConversationId", "UserId" HAVING count(*) > 1)
                       OR EXISTS (SELECT 1 FROM "BookAuthors" GROUP BY "BookId", "AuthorId" HAVING count(*) > 1)
                       OR EXISTS (SELECT 1 FROM "UserRatings" GROUP BY "RaterId", "UserId" HAVING count(*) > 1)
                       OR EXISTS (SELECT 1 FROM "UserProfiles" GROUP BY "UserId" HAVING count(*) > 1)
                    THEN RAISE EXCEPTION 'Duplicate records. Review CheckDuplicates.sql before applying MarketplaceIndexes.';
                    END IF;
                END $$;
                """);

            migrationBuilder.DropIndex(
                name: "IX_UserRatings_RaterId",
                table: "UserRatings");

            migrationBuilder.DropIndex(
                name: "IX_UserProfiles_UserId",
                table: "UserProfiles");

            migrationBuilder.DropIndex(
                name: "IX_Messages_ConversationId",
                table: "Messages");

            migrationBuilder.DropIndex(
                name: "IX_Favorites_UserId",
                table: "Favorites");

            migrationBuilder.DropIndex(
                name: "IX_ConversationParticipants_ConversationId",
                table: "ConversationParticipants");

            migrationBuilder.DropIndex(
                name: "IX_BookLikes_UserId",
                table: "BookLikes");

            migrationBuilder.DropIndex(
                name: "IX_BookAuthors_BookId",
                table: "BookAuthors");

            migrationBuilder.CreateIndex(
                name: "IX_UserRatings_RaterId_UserId",
                table: "UserRatings",
                columns: new[] { "RaterId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_UserId",
                table: "UserProfiles",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ConversationId_Id",
                table: "Messages",
                columns: new[] { "ConversationId", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_UserId_BookListingId",
                table: "Favorites",
                columns: new[] { "UserId", "BookListingId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConversationParticipants_ConversationId_UserId",
                table: "ConversationParticipants",
                columns: new[] { "ConversationId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BookLikes_UserId_BookId",
                table: "BookLikes",
                columns: new[] { "UserId", "BookId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BookAuthors_BookId_AuthorId",
                table: "BookAuthors",
                columns: new[] { "BookId", "AuthorId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserRatings_RaterId_UserId",
                table: "UserRatings");

            migrationBuilder.DropIndex(
                name: "IX_UserProfiles_UserId",
                table: "UserProfiles");

            migrationBuilder.DropIndex(
                name: "IX_Messages_ConversationId_Id",
                table: "Messages");

            migrationBuilder.DropIndex(
                name: "IX_Favorites_UserId_BookListingId",
                table: "Favorites");

            migrationBuilder.DropIndex(
                name: "IX_ConversationParticipants_ConversationId_UserId",
                table: "ConversationParticipants");

            migrationBuilder.DropIndex(
                name: "IX_BookLikes_UserId_BookId",
                table: "BookLikes");

            migrationBuilder.DropIndex(
                name: "IX_BookAuthors_BookId_AuthorId",
                table: "BookAuthors");

            migrationBuilder.CreateIndex(
                name: "IX_UserRatings_RaterId",
                table: "UserRatings",
                column: "RaterId");

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_UserId",
                table: "UserProfiles",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ConversationId",
                table: "Messages",
                column: "ConversationId");

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_UserId",
                table: "Favorites",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ConversationParticipants_ConversationId",
                table: "ConversationParticipants",
                column: "ConversationId");

            migrationBuilder.CreateIndex(
                name: "IX_BookLikes_UserId",
                table: "BookLikes",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_BookAuthors_BookId",
                table: "BookAuthors",
                column: "BookId");
        }
    }
}
