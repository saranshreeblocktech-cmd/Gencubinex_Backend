using Gencubinex.Models;
using Microsoft.Data.SqlClient;

namespace Gencubinex.Repositories
{
    public class SigninRepository : ISigninRepository
    {
        private readonly IConfiguration _configuration;

        public SigninRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // 🔥 CHECK USER LOGIN
        public async Task<bool> CheckUser(SigninModel model)
        {
            string conStr = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"SELECT COUNT(1) 
                                 FROM Users 
                                 WHERE Email=@Email AND Password=@Password";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Email", model.Email);
                cmd.Parameters.AddWithValue("@Password", model.Password);

                await con.OpenAsync();

                int count = (int)await cmd.ExecuteScalarAsync();

                return count > 0;
            }
        }

        // 🔥 SAVE OTP
        public async Task SaveOtp(string email, string otp)
        {
            string conStr = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"UPDATE Users 
                                 SET OTP=@OTP,
                                     OTPStatus=1,
                                     OTPExpiry = DATEADD(MINUTE,5,GETDATE())
                                 WHERE Email=@Email";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@OTP", otp);
                cmd.Parameters.AddWithValue("@Email", email);

                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        // 🔥 VERIFY OTP
        public async Task<bool> VerifyOtp(string email, string otp)
        {
            string conStr = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"SELECT COUNT(1) 
                                 FROM Users 
                                 WHERE Email=@Email 
                                 AND OTP=@OTP 
                                 AND OTPExpiry > GETDATE()";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@OTP", otp);

                await con.OpenAsync();

                int count = (int)await cmd.ExecuteScalarAsync();

                return count > 0;
            }
        }

        // 🔥 UPDATE LOGIN STATUS
        public async Task UpdateLoginStatus(string email)
        {
            string conStr = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"UPDATE Users 
                                 SET LoginStatus=1,
                                     OTPStatus=0
                                 WHERE Email=@Email";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Email", email);

                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }
    }
}