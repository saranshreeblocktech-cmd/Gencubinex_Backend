using Gencubinex.Models;

namespace Gencubinex.Repositories
{
    public interface ISigninRepository
    {
        Task<bool> CheckUser(SigninModel model);

        Task SaveOtp(string email, string otp);

        Task<bool> VerifyOtp(string email, string otp);

        Task UpdateLoginStatus(string email);
    }
}