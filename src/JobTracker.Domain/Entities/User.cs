using JobTracker.Domain.Errors;
using System;
using System.Collections.Generic;
using System.Text;

namespace JobTracker.Domain.Entities
{
    public class User: BaseEntity
    {
        public string FullName { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;
        public string? ProfilephotoPath { get; private set; }
        public string? University { get; private set; }
        public string? Major { get; private set; }
        public int? GraduationYear { get; private set; }
        public string? LinkedIn { get; private set; }
        public string? GitHub { get; private set; }
        public string? Location { get; private set; }
        public string? Bio { get; private set; }
        public bool IsEmailVerified { get; private set; } = false;
        public string Role { get; private set; } = "Applicant";

        //public ICollection<Application> Applications { get; private set; } = new List<Application>();
        //public ICollection<Resume> Resumes { get; private set; } = new List<Resume>();
        //public ICollection<Reminder> Reminders { get; private set; } = new List<Reminder>();
        //public ICollection<Notification> Notifications { get; private set; } = new List<Notification>();
        //public ICollection<Note> Notes { get; private set; } = new List<Note>();
        //public ICollection<Bookmark> Bookmarks { get; private set; } = new List<Bookmark>();
        //public ICollection<RefreshToken> RefreshTokens { get; private set; } = new List<RefreshToken>();
        //public ICollection<AuditLog> AuditLogs { get; private set; } = new List<AuditLog>();

        private User() { }

        public static Result<User> Create(string fullName, string email, string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return Result.Failure<User>(Error.NullValue(nameof(fullName)));

            if (string.IsNullOrWhiteSpace(email))
                return Result.Failure<User>(Error.NullValue(nameof(email)));

            if (string.IsNullOrWhiteSpace(passwordHash))
                return Result.Failure<User>(Error.NullValue(nameof(passwordHash)));

            var user = new User
            {
                FullName = fullName,
                Email = email,
                PasswordHash = passwordHash
            };

            return Result.Success(user);
        }

        public Result UpdateProfile(
            string fullName,
            string? university,
            string? major,
            int? graduationYear,
            string? linkedIn,
            string? gitHub,
            string? location,
            string? bio)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return Result.Failure(Error.NullValue(nameof(fullName)));

            if (graduationYear.HasValue && (graduationYear < 1950 || graduationYear > DateTime.UtcNow.Year + 10))
                return Result.Failure(UserErrors.InvalidGraduationYear);

            FullName = fullName.Trim();
            University = university?.Trim();
            Major = major?.Trim();
            GraduationYear = graduationYear;
            LinkedIn = linkedIn?.Trim();
            GitHub = gitHub?.Trim();
            Location = location?.Trim();
            Bio = bio?.Trim();

            MarkAsUpdated();
            return Result.Success();
        }

        public Result UpdateProfilePhoto(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return Result.Failure(Error.NullValue(nameof(filePath)));

            ProfilephotoPath = filePath;

            MarkAsUpdated();

            return Result.Success();
        }
    }
}
