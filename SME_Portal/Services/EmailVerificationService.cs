using Microsoft.EntityFrameworkCore;
using SME_Portal.Data;
using SME_Portal.Dtos.User;
using SME_Portal.Interfaces;
using SME_Portal.Models;
using SME_Portal.Models.Enums;
using System.Security.Cryptography;
using System.Text;
using static SME_Portal.Filters.Permissions;

namespace SME_Portal.Services
{
    public class EmailVerificationService : IEmailVerificationService
    {
        private readonly ApplicationDbContext _db;
        private readonly IEmailSender _email;
        private readonly IConfiguration _config;
        private const int MaxAttempts = 5;

        public EmailVerificationService(ApplicationDbContext db, IEmailSender email, IConfiguration config)
        { _db = db; _email = email; _config = config; }

        public async Task SendCodeAsync(ApplicationUser user, CodePurpose purpose)
        {
            var old = await _db.EmailVerificationCodes
         .Where(c => c.UserId == user.Id && c.Purpose == purpose && !c.IsUsed)
         .ToListAsync();
            old.ForEach(c => c.IsUsed = true);

            var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");

            _db.EmailVerificationCodes.Add(new EmailVerificationCode
            {
                UserId = user.Id,
                Purpose = purpose,
                CodeHash = Hash(code),
                ExpiresAt = DateTime.UtcNow.AddMinutes(10)
            });
            await _db.SaveChangesAsync();

            var (subject, text) = purpose == CodePurpose.PasswordReset
                ? ("Reset your password", "Your password reset code is")
                : ("Verify your email", "Your verification code is");

            await _email.SendAsync(user.Email!, subject,
                $"<p>{text} <b>{code}</b>. It expires in 10 minutes.</p>" +
                "<p>If you didn't request this, ignore this email.</p>");

        }

        public async Task<(bool ok, string? error)> VerifyAsync(VerifyUserDto verifyUser)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == verifyUser.Email);
            if (user is null) return (false, "Invalid code.");
            if (user.EmailConfirmed && verifyUser.purpose == CodePurpose.EmailVerification) return (true, null);

            var record = await _db.EmailVerificationCodes
                .Where(c => c.UserId == user.Id && !c.IsUsed && c.Purpose == verifyUser.purpose)
                .OrderByDescending(c => c.CreatedAt)
                .FirstOrDefaultAsync();
            if (record is null)
                return (false, "InValid Code");
            if (record is null || record.ExpiresAt < DateTime.UtcNow)
                return (false, "Code expired. Request a new one.");

            if (record.FailedAttempts >= MaxAttempts)
                return (false, "Too many attempts. Request a new code.");

            var valid = CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(record.CodeHash),
                Encoding.UTF8.GetBytes(Hash(verifyUser.Code)));

            if (!valid)
            {
                record.FailedAttempts++;
                await _db.SaveChangesAsync();
                return (false, "Invalid code.");
            }

            record.IsUsed = true;
            user.EmailConfirmed = true;
            await _db.SaveChangesAsync();
            return (true, null);
          
        }

        // HMAC with a server secret, so a leaked DB can't be brute-forced easily
        private string Hash(string code)
        {
            var key = Encoding.UTF8.GetBytes(_config["Security:CodePepper"]!);
            return Convert.ToHexString(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(code)));
        }
    }
}
