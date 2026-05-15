using Gencubinex.Models;
using Gencubinex.Repositories;
using System.Net;
using System.Net.Mail;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace Gencubinex.Services
{
    public class SigninService
    {
        private readonly ISigninRepository _repo;

        public SigninService(ISigninRepository repo)
        {
            _repo = repo;
        }

        // 🔥 LOGIN
        public async Task<string> Login(SigninModel model)
        {
            var isValid = await _repo.CheckUser(model);

            if (!isValid)
                return "Invalid Email or Password";

            var otp = new Random().Next(10000, 99999).ToString();

            await _repo.SaveOtp(model.Email, otp);

            //SendEmail(model.Email, otp);
            await SendEmail(model.Email, otp);
            return "OTP Sent";
        }

        // 🔥 VERIFY OTP
        public async Task<string> VerifyOtp(SigninModel model)
        {
            var valid = await _repo.VerifyOtp(model.Email, model.OTP);

            if (!valid)
                return "Invalid or Expired OTP";

            await _repo.UpdateLoginStatus(model.Email);

            return "Login Success";
        }


        private async Task SendEmail(string toEmail, string otp)
        {
           
           var apiKey = builder.Configuration["SendGrid:ApiKey"];
            var client = new SendGridClient(apiKey);

            var from = new EmailAddress("dkshreeblocktech@gmail.com", "Gencubinex");
            var to = new EmailAddress(toEmail);

            var subject = "OTP Verification";
            var plainTextContent = $"Your OTP is {otp}. Valid for 5 minutes.";

            var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, null);

            await client.SendEmailAsync(msg);
        }
    }
}