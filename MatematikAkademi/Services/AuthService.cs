using System.Security.Cryptography;
using MatematikAkademi.Data;

namespace MatematikAkademi.Services
{
    /// <summary>Giriş yapmış kullanıcıyı uygulama boyunca tutar.</summary>
    public static class Session
    {
        public static User CurrentUser { get; set; }

        public static int UserId => CurrentUser?.Id ?? 0;
    }

    /// <summary>Şifreler düz metin olarak değil, PBKDF2 (SHA-256) özeti + tuz olarak saklanır.</summary>
    public static class PasswordHasher
    {
        private const int Iterations = 100_000;
        private const int KeySize = 32;

        public static (string hash, string salt) Hash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, KeySize);
            return (Convert.ToBase64String(hash), Convert.ToBase64String(salt));
        }

        public static bool Verify(string password, string hashBase64, string saltBase64)
        {
            byte[] salt = Convert.FromBase64String(saltBase64);
            byte[] expected = Convert.FromBase64String(hashBase64);
            byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, KeySize);
            return CryptographicOperations.FixedTimeEquals(expected, actual);
        }
    }

    public static class AuthService
    {
        public static User Login(string userName, string password)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrEmpty(password)) return null;

            using var db = new AppDbContext();
            string name = userName.Trim().ToLower();
            var user = db.Users.FirstOrDefault(u => u.UserName.ToLower() == name);
            if (user == null) return null;

            return PasswordHasher.Verify(password, user.PasswordHash, user.PasswordSalt) ? user : null;
        }

        /// <returns>Hata mesajı; başarılıysa null.</returns>
        public static string Register(string userName, string fullName, string email, string title, string bio,
                                      string password, string passwordAgain)
        {
            userName = userName?.Trim() ?? "";
            fullName = fullName?.Trim() ?? "";
            email = email?.Trim() ?? "";

            if (userName.Length < 3)
                return "Kullanıcı adı en az 3 karakter olmalıdır.";
            if (!userName.All(ch => char.IsLetterOrDigit(ch) || ch == '_' || ch == '.'))
                return "Kullanıcı adı yalnızca harf, rakam, '_' ve '.' içerebilir.";
            if (fullName.Length < 3)
                return "Lütfen adınızı ve soyadınızı girin.";
            if (email.Length > 0 && (!email.Contains('@') || !email.Contains('.')))
                return "Geçerli bir e-posta adresi girin.";
            if (string.IsNullOrEmpty(password) || password.Length < 6)
                return "Şifre en az 6 karakter olmalıdır.";
            if (!password.Any(char.IsDigit) || !password.Any(char.IsLetter))
                return "Şifre en az bir harf ve bir rakam içermelidir.";
            if (password != passwordAgain)
                return "Şifreler birbiriyle eşleşmiyor.";

            using var db = new AppDbContext();
            string lower = userName.ToLower();
            if (db.Users.Any(u => u.UserName.ToLower() == lower))
                return "Bu kullanıcı adı zaten alınmış.";

            var (hash, salt) = PasswordHasher.Hash(password);
            db.Users.Add(new User
            {
                UserName = userName, FullName = fullName, Email = email, Title = title, Bio = bio,
                PasswordHash = hash, PasswordSalt = salt
            });
            db.SaveChanges();
            return null;
        }
    }
}
