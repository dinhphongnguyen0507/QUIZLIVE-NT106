using QUIZLIVE.server.Models;
using QUIZLIVE.server.Repositories;
using QUIZLIVE.server.Services;
using QUIZLIVE.shared.Auth;
using QUIZLIVE.shared.Auth;
using QUIZLIVE.shared.Messages;

namespace QUIZLIVE.server.Services
{
    public class AuthService
    {
        private readonly HostRepository repository =
            new HostRepository();

        public AuthResponse Register(RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.FullName) ||
                string.IsNullOrWhiteSpace(request.Username) ||
                string.IsNullOrEmpty(request.Password))
            {
                return new AuthResponse
                {
                    Success = false,
                    Message = "Vui long nhap day du thong tin."
                };
            }

            string username = request.Username.Trim();
            string fullName = request.FullName.Trim();

            if (username.Length > 50 || fullName.Length > 100)
            {
                return new AuthResponse
                {
                    Success = false,
                    Message = "Thong tin vuot qua do dai cho phep."
                };
            }

            if (repository.UsernameExists(username))
            {
                return new AuthResponse
                {
                    Success = false,
                    Message = "Username da ton tai."
                };
            }

            var passwordData =
                PasswordHasher.CreateHash(request.Password);

            HostAccount host = new HostAccount
            {
                Username = username,
                FullName = fullName,
                PasswordHash = passwordData.Hash,
                PasswordSalt = passwordData.Salt
            };

            bool result = repository.RegisterHost(host);

            return new AuthResponse
            {
                Success = result,
                Message = result
                    ? "Dang ky thanh cong."
                    : "Dang ky that bai."
            };
        }
        public AuthResponse Login(LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) ||
                string.IsNullOrEmpty(request.Password))
            {
                return new AuthResponse
                {
                    Success = false,
                    Message = "Vui long nhap day du thong tin."
                };
            }

            string username = request.Username.Trim();

            HostAccount? host =
                repository.GetHostByUsername(username);

            if (host == null)
            {
                return new AuthResponse
                {
                    Success = false,
                    Message = "Tai khoan hoac mat khau khong dung."
                };
            }

            bool passwordValid = PasswordHasher.VerifyPassword(
                request.Password,
                host.PasswordHash,
                host.PasswordSalt
            );

            if (!passwordValid)
            {
                return new AuthResponse
                {
                    Success = false,
                    Message = "Tai khoan hoac mat khau khong dung."
                };
            }

            return new AuthResponse
            {
                Success = true,
                Message = "Dang nhap thanh cong.",
                HostId = host.HostId,
                FullName = host.FullName
            };

        }
    }
}