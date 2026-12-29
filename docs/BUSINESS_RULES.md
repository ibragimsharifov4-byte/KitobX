# Marketplace rules

An active listing can have one open reservation. Buyers cannot reserve their own books. Retrying does not extend the 30-minute deadline. A new request closes expired history even before Quartz runs. Advisory lock 21 serializes operations per listing. Starting a handover consumes a matching reservation.

A seller starts the transfer in a two-person chat. The recipient confirms receipt. Completion closes competing requests and unlocks feedback. The existing exchange proposal starts with one listing and participants agree on the other book in chat. For a paired transfer the first owner reserves the second listing. Its owner selects it during confirmation. Both listings are locked in numerical order and transition together. The original single-listing flow remains available.

Personal ordering adds four points for a favorite genre, two for a viewed genre and one for a city match. View count and listing ID break ties. History is book-based and only covers visible listings.

## Reservations and negotiated prices

An initial request occupies one slot for 30 minutes. Only the listing owner can approve or reject its current request ID. Approval sets ApprovedAt and a new UTC deadline 24 hours ahead. An open row is unique per listing. A competing request returns 409. ClosedAt and Reason preserve transitions. Quartz expires holds and promotions each minute. Price proposals expire after 24 hours. Only the recipient can accept, decline or counter. Agreement does not initiate payment or change the displayed price.

## Exchange discovery

An edge goes from a reader with a matching title wish to the owner of an active, unreserved exchange listing. Depth-first traversal uses 2–4 distinct readers. Rotating the ordered listing IDs to the smallest first produces one key. The exploration limit is 2,000 edges, 20,000 steps and 30 matches. One vote is allowed per user and key. A negative vote hides that proposal. Unanimity signals agreement only. Physical transfers still require the chat workflow.

## Seller data

The dashboard filters reservations, current favorites and confirmed handovers by period. Views and followers are lifetime totals. CSV includes numeric listing identifiers and counts. Deleted listings are excluded from the listing breakdown.
