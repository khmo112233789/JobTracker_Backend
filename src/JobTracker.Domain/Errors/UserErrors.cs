using System;
using System.Collections.Generic;
using System.Text;

namespace JobTracker.Domain.Errors
{
    public static class UserErrors
    {
        public static readonly Error EmailAlreadyExists =
            new("User.EmailAlreadyExists", "A user with this email already exists.");

        public static readonly Error EmailNotVerified =
            new("User.EmailNotVerified", "Email address has not been verified.");

        public static readonly Error AlreadyVerified =
            new("User.AlreadyVerified", "Email is already verified.");

        public static readonly Error InvalidCredentials =
            new("User.InvalidCredentials", "Email or password is incorrect.");

        public static readonly Error InvalidGraduationYear =
            new("User.InvalidGraduationYear", "Graduation year must be a valid year.");

        public static readonly Error AlreadyAdmin =
            new("User.AlreadyAdmin", "User is already an admin.");
    }
}
