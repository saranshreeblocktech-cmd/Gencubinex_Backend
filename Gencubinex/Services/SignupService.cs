using Amazon;
using Amazon.S3;
using Amazon.S3.Transfer;
using Gencubinex.Models;
using Gencubinex.Repositories;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace Gencubinex.Services
{
    //public class SignupService
    //{
    //    private readonly ISignupRepository _repo;

    //    public SignupService(ISignupRepository repo)
    //    {
    //        _repo = repo;
    //    }

    //    //public void RegisterUser(SignupModel model)
    //    //{
    //    //    _repo.RegisterUser(model);
    //    //}

    //    public async Task RegisterUser(SignupModel model)
    //    {
    //        await _repo.RegisterUser(model);
    //    }

    //}

    public class SignupService
    {
        private readonly ISignupRepository _repo;
        private readonly ISigninRepository _repo1;
        private readonly IWebHostEnvironment _env;

        public SignupService(ISignupRepository repo, ISigninRepository repo1, IWebHostEnvironment env)
        {
            _repo = repo;
            _repo1 = repo1;
            _env = env;
        }

        public async Task<bool> Register(SignupModel model)
        {
            model.AadharPhotoPath = await SaveFile(model.AadharPhoto, "Aadhar");
            model.PanCardPath = await SaveFile(model.PanCard, "PAN");

            model.BankStatementPath = await SaveFile(model.BankStatement, "Bank");
            model.SourceOfFundPath = await SaveFile(model.SourceOfFund, "Fund");
            model.SourceOfWealthPath = await SaveFile(model.SourceOfWealth, "Wealth");

            model.VideoPath = await SaveFile(model.VideoFile, "Video");

            // ✅ ADD THESE
            model.SpouseAadharPhotoPath = await SaveFile(model.SpouseAadharPhoto, "SpouseAadhar");
            model.SpousePanCardPath = await SaveFile(model.SpousePanCard, "SpousePAN");

            model.AddressVerificationPath = await SaveFile(model.AddressVerification, "AddressProof");
            model.AgreementPDFPath = await SaveFile(model.AgreementPDF, "Agreement");

            var isSaved = await _repo.SaveUser(model);

            if (!isSaved)
                return false; 
            var otp = new Random().Next(10000, 99999).ToString();
            await _repo.SaveUser1(model);
            await _repo1.SaveOtp(model.Email, otp);
            await SendEmail(model.Email, otp);

            return true;
        }

        public async Task<string> VerifyOtp(SigninModel model)
        {
            var valid = await _repo1.VerifyOtp(model.Email, model.OTP);

            if (!valid)
                return "Invalid or Expired OTP";

            await _repo1.UpdateLoginStatus(model.Email);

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
        private async Task<string> SaveFile(IFormFile file, string folder)
        {
            if (file == null) return null;

            var uploadPath = Path.Combine(_env.ContentRootPath, "Uploads", folder);

            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

            var fullPath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"Uploads/{folder}/{fileName}";
        }
    }
}


