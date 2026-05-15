using Gencubinex.Models;
using Gencubinex.Services;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Gencubinex.Repositories
{
    public class SignupRepository : ISignupRepository
    {
        private readonly IConfiguration _configuration;
        private readonly S3Service _s3Service;

        public SignupRepository(IConfiguration configuration, S3Service s3Service)
        {
            _configuration = configuration;
            _s3Service = s3Service;
        }
        


        public async Task<bool> SaveUser(SignupModel model)
        {
            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                using (SqlCommand cmd = new SqlCommand("sp_UserSignup", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@PageName", model.PageName);
                    cmd.Parameters.AddWithValue("@Email", model.Email);
                    cmd.Parameters.AddWithValue("@Password", model.Password);
                    cmd.Parameters.AddWithValue("@PhoneNumber", model.PhoneNumber);
                    cmd.Parameters.AddWithValue("@DateOfBirth", model.DateOfBirth);

                    cmd.Parameters.AddWithValue("@AadharNumber", model.AadharNumber);
                    cmd.Parameters.AddWithValue("@AadharPhotoPath", model.AadharPhotoPath);

                    cmd.Parameters.AddWithValue("@PanNumber", model.PanNumber);
                    cmd.Parameters.AddWithValue("@PanCardPath", model.PanCardPath);

                    cmd.Parameters.AddWithValue("@Gender", model.Gender);
                    cmd.Parameters.AddWithValue("@Address", model.Address);
                    cmd.Parameters.AddWithValue("@City", model.City);
                    cmd.Parameters.AddWithValue("@State", model.State);
                    cmd.Parameters.AddWithValue("@Pincode", model.Pincode);
                    cmd.Parameters.AddWithValue("@Country", model.Country);

                    cmd.Parameters.AddWithValue("@FatherName", model.FatherName);
                    cmd.Parameters.AddWithValue("@MotherName", model.MotherName);
                    cmd.Parameters.AddWithValue("@MaritalStatus", model.MaritalStatus);

                    cmd.Parameters.AddWithValue("@SpouseName", model.SpouseName ?? "");
                    cmd.Parameters.AddWithValue("@SpouseAadharNumber", model.SpouseAadharNumber ?? "");
                    cmd.Parameters.AddWithValue("@SpouseAadharPhotoPath", model.SpouseAadharPhotoPath ?? "");
                    cmd.Parameters.AddWithValue("@SpousePanNumber", model.SpousePanNumber ?? "");
                    cmd.Parameters.AddWithValue("@SpousePanCardPath", model.SpousePanCardPath ?? "");

                    cmd.Parameters.AddWithValue("@AccountHolderName", model.AccountHolderName);
                    cmd.Parameters.AddWithValue("@AccountNumber", model.AccountNumber);
                    cmd.Parameters.AddWithValue("@IFSCCode", model.IFSCCode);
                    cmd.Parameters.AddWithValue("@BankName", model.BankName);

                    cmd.Parameters.AddWithValue("@BankStatementPath", model.BankStatementPath);
                    cmd.Parameters.AddWithValue("@SourceOfFundPath", model.SourceOfFundPath);
                    cmd.Parameters.AddWithValue("@SourceOfWealthPath", model.SourceOfWealthPath);

                    cmd.Parameters.AddWithValue("@AddressVerificationPath", model.AddressVerificationPath ?? "");
                    cmd.Parameters.AddWithValue("@DeclarationPath", model.DeclarationPath ?? "");
                    cmd.Parameters.AddWithValue("@CustomerUndertakePath", model.CustomerUndertakePath ?? "");
                    cmd.Parameters.AddWithValue("@GDPRPath", model.GDPRPath ?? "");

                    cmd.Parameters.AddWithValue("@AgreementPDFPath", model.AgreementPDFPath ?? "");
                    cmd.Parameters.AddWithValue("@VideoPath", model.VideoPath);

                    await con.OpenAsync();
                    var result = await cmd.ExecuteNonQueryAsync();

                    return result > 0;
                }
            }
        }

        public async Task<bool> SaveUser1(SignupModel model)
        {
            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                using (SqlCommand cmd = new SqlCommand("sp_UserSignup1", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FirstName", model.PageName);
                    cmd.Parameters.AddWithValue("@LastName", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Email", model.Email);
                    cmd.Parameters.AddWithValue("@Password", model.Password);
                    cmd.Parameters.AddWithValue("@OTP", DBNull.Value);
                    cmd.Parameters.AddWithValue("@OTPExpiry", DBNull.Value);
                    cmd.Parameters.AddWithValue("@OTPStatus", 1);
                    cmd.Parameters.AddWithValue("@Status", 1);
                    cmd.Parameters.AddWithValue("@LoginStatus", 1);
                    cmd.Parameters.AddWithValue("@CreatedBy", DBNull.Value);


                    await con.OpenAsync();
                    var result = await cmd.ExecuteNonQueryAsync();

                    return result > 0;
                }
            }
        }
    }
}

