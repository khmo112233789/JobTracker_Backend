using System;
using System.Collections.Generic;
using System.Text;

namespace JobTracker.Domain.Errors
{
    public static class ApplicationErrors
    {
        public static Error InvalidStatusTransition(string from, string to) =>
            new("Application.InvalidStatusTransition",
                $"Cannot transition application status from '{from}' to '{to}'.");

        public static readonly Error OfferRequiresInterview =
           new("Application.OfferRequiresInterview",
               "An application cannot move to Offer without a passed interview.");

        public static readonly Error Locked =
            new("Application.Locked",
                "Rejected or Withdrawn applications cannot be modified.");

        public static readonly Error AlreadyArchived =
            new("Application.AlreadyArchived", "Application is already archived.");

        public static readonly Error NotArchived =
            new("Application.NotArchived", "Application is not archived.");

        public static readonly Error AlreadyDeleted =
           new("Application.AlreadyDeleted", "Application is already deleted.");
    }
}
