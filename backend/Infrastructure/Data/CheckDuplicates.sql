SELECT 'BookLike' AS entity,count(*) AS duplicates FROM (SELECT 1 FROM "BookLikes" GROUP BY "UserId","BookId" HAVING count(*)>1) d
UNION ALL
SELECT 'Favorite' AS entity,count(*) AS duplicates FROM (SELECT 1 FROM "Favorites" GROUP BY "UserId","BookListingId" HAVING count(*)>1) d
UNION ALL
SELECT 'ConversationParticipant' AS entity,count(*) AS duplicates FROM (SELECT 1 FROM "ConversationParticipants" GROUP BY "ConversationId","UserId" HAVING count(*)>1) d
UNION ALL
SELECT 'BookAuthor' AS entity,count(*) AS duplicates FROM (SELECT 1 FROM "BookAuthors" GROUP BY "BookId","AuthorId" HAVING count(*)>1) d
UNION ALL
SELECT 'UserRating' AS entity,count(*) AS duplicates FROM (SELECT 1 FROM "UserRatings" GROUP BY "RaterId","UserId" HAVING count(*)>1) d
UNION ALL
SELECT 'UserProfile' AS entity,count(*) AS duplicates FROM (SELECT 1 FROM "UserProfiles" GROUP BY "UserId" HAVING count(*)>1) d;
