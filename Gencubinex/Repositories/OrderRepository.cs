using Dapper;
using Gencubinex.Models;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Diagnostics.Metrics;
using System.Net;
using System.Reflection;

namespace Gencubinex.Repositories
{
    public class OrderRepository
    {
        private readonly IConfiguration _config;

        public OrderRepository(IConfiguration config)
        {
            _config = config;
        }


        public async Task UpdateStatusAll(string Email, string Status)
        {
            using SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            await con.OpenAsync();

            string UpdateQuery = @"Update UserSignup set Status = '" + Status + "' where Email = '" + Email + "'";

            SqlCommand UpdateCmd = new SqlCommand(UpdateQuery, con);

            UpdateCmd.Parameters.AddWithValue("@Status", Status);
            UpdateCmd.Parameters.AddWithValue("@Email", Email);
            await UpdateCmd.ExecuteNonQueryAsync();
        }

        public async Task SaveOrder(OrderModel model)
        {
            using SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            // 🔥 CALCULATE
            decimal serviceCharge = model.TotalVolumeINR * 0.001m; // 0.1%
            decimal tax = serviceCharge * 0.18m; // 18%

            string query = @"INSERT INTO Orders
        (UserName, UserEmail, Type,
         OrderValueUSDT, OrderValueINR,
         TotalVolumeUSDT, TotalVolumeINR,
         ServiceCharge, TaxPaid,
         FeeINR, TxnId)
        VALUES
        (@Name, @Email, @Type,
         @OVUSDT, @OVINR,
         @TVUSDT, @TVINR,
         @SC, @Tax,
         @Fee, @TxnId)";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Name", model.UserName);
            cmd.Parameters.AddWithValue("@Email", model.UserEmail);
            cmd.Parameters.AddWithValue("@Type", model.Type);

            cmd.Parameters.AddWithValue("@OVUSDT", model.OrderValueUSDT);
            cmd.Parameters.AddWithValue("@OVINR", model.OrderValueINR);

            cmd.Parameters.AddWithValue("@TVUSDT", model.TotalVolumeUSDT);
            cmd.Parameters.AddWithValue("@TVINR", model.TotalVolumeINR);

            cmd.Parameters.AddWithValue("@SC", serviceCharge);
            cmd.Parameters.AddWithValue("@Tax", tax);

            cmd.Parameters.AddWithValue("@Fee", model.FeeINR);
            cmd.Parameters.AddWithValue("@TxnId", model.TxnId);

            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<List<OrderModel>> GetOrders(string email)
        {
            List<OrderModel> list = new();

            using SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            string query = "SELECT * FROM Orders WHERE UserEmail=@Email ORDER BY Id DESC";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Email", email);

            await con.OpenAsync();
            SqlDataReader dr = await cmd.ExecuteReaderAsync();

            while (await dr.ReadAsync())
            {
                list.Add(new OrderModel
                {
                    UserName = dr["UserName"].ToString(),
                    UserEmail = dr["UserEmail"].ToString(),
                    Type = dr["Type"].ToString(),

                    OrderValueUSDT = Convert.ToDecimal(dr["OrderValueUSDT"]),
                    OrderValueINR = Convert.ToDecimal(dr["OrderValueINR"]),

                    TotalVolumeUSDT = Convert.ToDecimal(dr["TotalVolumeUSDT"]),
                    TotalVolumeINR = Convert.ToDecimal(dr["TotalVolumeINR"]),

                    ServiceCharge = Convert.ToDecimal(dr["ServiceCharge"]),
                    TaxPaid = Convert.ToDecimal(dr["TaxPaid"]),

                    FeeINR = Convert.ToDecimal(dr["FeeINR"]),
                    TxnId = dr["TxnId"].ToString(),

                    CreatedDate = Convert.ToDateTime(dr["CreatedDate"])
                });
            }

            return list;
        }
        public async Task<List<OrderModel>> GetAllOrders()
        {
            List<OrderModel> list = new();

            using SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            string query = "SELECT * FROM Orders ORDER BY Id DESC";

            SqlCommand cmd = new SqlCommand(query, con);

            await con.OpenAsync();
            SqlDataReader dr = await cmd.ExecuteReaderAsync();

            while (await dr.ReadAsync())
            {
                list.Add(new OrderModel
                {
                    UserName = dr["UserName"].ToString(),
                    UserEmail = dr["UserEmail"].ToString(),
                    Type = dr["Type"].ToString(),

                    OrderValueUSDT = Convert.ToDecimal(dr["OrderValueUSDT"]),
                    OrderValueINR = Convert.ToDecimal(dr["OrderValueINR"]),

                    TotalVolumeUSDT = Convert.ToDecimal(dr["TotalVolumeUSDT"]),
                    TotalVolumeINR = Convert.ToDecimal(dr["TotalVolumeINR"]),

                    ServiceCharge = Convert.ToDecimal(dr["ServiceCharge"]),
                    TaxPaid = Convert.ToDecimal(dr["TaxPaid"]),

                    FeeINR = Convert.ToDecimal(dr["FeeINR"]),
                    TxnId = dr["TxnId"].ToString(),

                    CreatedDate = Convert.ToDateTime(dr["CreatedDate"])
                });
            }

            return list;
        }

        public async Task<List<OrderModel>> GetAll()
        {
            List<OrderModel> list = new();

            using SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            string query = "SELECT * FROM CoinPrices ORDER BY Id ASC";

            SqlCommand cmd = new SqlCommand(query, con);

            await con.OpenAsync();
            SqlDataReader dr = await cmd.ExecuteReaderAsync();

            while (await dr.ReadAsync())
            {
                list.Add(new OrderModel
                {
                    CoinType = dr["CoinType"].ToString(),
                    Latest = Convert.ToDecimal(dr["Latest"]),
                    Last = Convert.ToDecimal(dr["Last"]),
                    ChangeValue = Convert.ToDecimal(dr["ChangeValue"]),
                    CreatedDate = Convert.ToDateTime(dr["CreatedDate"])
                });
            }

            return list;
        }

        public async Task UpdatePrice(string coin, decimal newValue)
        {
            using SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            await con.OpenAsync();

            // 🔥 Get last latest value
            string getQuery = "SELECT TOP 1 * FROM CoinPrices WHERE CoinType=@coin ORDER BY Id DESC";

            SqlCommand getCmd = new SqlCommand(getQuery, con);
            getCmd.Parameters.AddWithValue("@coin", coin);

            SqlDataReader dr = await getCmd.ExecuteReaderAsync();

            decimal last = 0;

            if (await dr.ReadAsync())
            {
                last = Convert.ToDecimal(dr["Latest"]);
            }

            await dr.CloseAsync();

            decimal change = newValue - last;

            // 🔥 Insert new record
            string insertQuery = @"INSERT INTO CoinPrices
        (CoinType, Latest, Last, ChangeValue, CreatedDate)
        VALUES (@coin, @latest, @last, @change, GETDATE())";

            SqlCommand insertCmd = new SqlCommand(insertQuery, con);

            insertCmd.Parameters.AddWithValue("@coin", coin);
            insertCmd.Parameters.AddWithValue("@latest", newValue);
            insertCmd.Parameters.AddWithValue("@last", last);
            insertCmd.Parameters.AddWithValue("@change", change);

            await insertCmd.ExecuteNonQueryAsync();
        }

        public async Task<List<SignupModel>> GetPendingUsers()
        {
            List<SignupModel> list = new();

            using SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            string query = "SELECT * FROM UserSignup WHERE Status='Pending' ORDER BY Id DESC";

            SqlCommand cmd = new SqlCommand(query, con);

            await con.OpenAsync();
            SqlDataReader dr = await cmd.ExecuteReaderAsync();

            while (await dr.ReadAsync())
            {
                list.Add(new SignupModel
                {
                    PageName = dr["PageName"].ToString(),
                    Email = dr["Email"].ToString(),
                    PhoneNumber = dr["PhoneNumber"].ToString(),
                    Status = dr["Status"].ToString(),

                    DateOfBirth = Convert.ToDateTime(dr["DateOfBirth"].ToString()),
                    AadharNumber = dr["AadharNumber"].ToString(),
                    AadharPhotoPath = dr["AadharPhotoPath"].ToString(),
                    PanNumber = dr["PanNumber"].ToString(),
                    PanCardPath = dr["PanCardPath"].ToString(),
                    Gender = dr["Gender"].ToString(),
                    Address = dr["Address"].ToString(),
                    City = dr["City"].ToString(),
                    State = dr["State"].ToString(),
                    Pincode = dr["Pincode"].ToString(),
                    Country = dr["Country"].ToString(),
                    FatherName = dr["FatherName"].ToString(),
                    MotherName = dr["MotherName"].ToString(),
                    MaritalStatus = dr["MaritalStatus"].ToString(),
                    SpouseName = dr["SpouseName"].ToString(),
                    SpouseAadharNumber = dr["SpouseAadharNumber"].ToString(),
                    SpouseAadharPhotoPath = dr["SpouseAadharPhotoPath"].ToString(),
                    SpousePanNumber = dr["SpousePanNumber"].ToString(),
                    SpousePanCardPath = dr["SpousePanCardPath"].ToString(),
                    AccountHolderName = dr["AccountHolderName"].ToString(),
                    AccountNumber = dr["AccountNumber"].ToString(),
                    IFSCCode = dr["IFSCCode"].ToString(),
                    BankName = dr["BankName"].ToString(),
                    BankStatementPath = dr["BankStatementPath"].ToString(),
                    SourceOfFundPath = dr["SourceOfFundPath"].ToString(),
                    SourceOfWealthPath = dr["SourceOfWealthPath"].ToString(),
                    AddressVerificationPath = dr["AddressVerificationPath"].ToString(),
                    DeclarationPath = dr["DeclarationPath"].ToString(),
                    CustomerUndertakePath = dr["CustomerUndertakePath"].ToString(),
                    GDPRPath = dr["GDPRPath"].ToString(),
                    AgreementPDFPath = dr["AgreementPDFPath"].ToString(),
                    VideoPath = dr["VideoPath"].ToString()
                });
            }

            return list;
        }

        public async Task<List<SignupModel>> GetPAllUsers()
        {
            List<SignupModel> list = new();

            using SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            string query = "SELECT * FROM UserSignup ORDER BY Id DESC";

            SqlCommand cmd = new SqlCommand(query, con);

            await con.OpenAsync();
            SqlDataReader dr = await cmd.ExecuteReaderAsync();

            while (await dr.ReadAsync())
            {
                list.Add(new SignupModel
                {
                    PageName = dr["PageName"].ToString(),
                    Email = dr["Email"].ToString(),
                    PhoneNumber = dr["PhoneNumber"].ToString(),
                    Status = dr["Status"].ToString(),


                    DateOfBirth = Convert.ToDateTime(dr["DateOfBirth"].ToString()),
                    AadharNumber = dr["AadharNumber"].ToString(),
                    AadharPhotoPath = dr["AadharPhotoPath"].ToString(),
                    PanNumber = dr["PanNumber"].ToString(),
                    PanCardPath = dr["PanCardPath"].ToString(),
                    Gender = dr["Gender"].ToString(),
                    Address = dr["Address"].ToString(),
                    City = dr["City"].ToString(),
                    State = dr["State"].ToString(),
                    Pincode = dr["Pincode"].ToString(),
                    Country = dr["Country"].ToString(),
                    FatherName = dr["FatherName"].ToString(),
                    MotherName = dr["MotherName"].ToString(),
                    MaritalStatus = dr["MaritalStatus"].ToString(),
                    SpouseName = dr["SpouseName"].ToString(),
                    SpouseAadharNumber = dr["SpouseAadharNumber"].ToString(),
                    SpouseAadharPhotoPath = dr["SpouseAadharPhotoPath"].ToString(),
                    SpousePanNumber = dr["SpousePanNumber"].ToString(),
                    SpousePanCardPath = dr["SpousePanCardPath"].ToString(),
                    AccountHolderName = dr["AccountHolderName"].ToString(),
                    AccountNumber = dr["AccountNumber"].ToString(),
                    IFSCCode = dr["IFSCCode"].ToString(),
                    BankName = dr["BankName"].ToString(),
                    BankStatementPath = dr["BankStatementPath"].ToString(),
                    SourceOfFundPath = dr["SourceOfFundPath"].ToString(),
                    SourceOfWealthPath = dr["SourceOfWealthPath"].ToString(),
                    AddressVerificationPath = dr["AddressVerificationPath"].ToString(),
                    DeclarationPath = dr["DeclarationPath"].ToString(),
                    CustomerUndertakePath = dr["CustomerUndertakePath"].ToString(),
                    GDPRPath = dr["GDPRPath"].ToString(),
                    AgreementPDFPath = dr["AgreementPDFPath"].ToString(),
                    VideoPath = dr["VideoPath"].ToString()
                });
            }

            return list;
        }

        public async Task<List<SignupModel>> GetApprovedUsers()
        {
            List<SignupModel> list = new();

            using SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            string query = "SELECT * FROM UserSignup WHERE Status='Approved' ORDER BY Id DESC";

            SqlCommand cmd = new SqlCommand(query, con);

            await con.OpenAsync();
            SqlDataReader dr = await cmd.ExecuteReaderAsync();

            while (await dr.ReadAsync())
            {
                list.Add(new SignupModel
                {
                    PageName = dr["PageName"].ToString(),
                    Email = dr["Email"].ToString(),
                    PhoneNumber = dr["PhoneNumber"].ToString(),
                    Status = dr["Status"].ToString(),

                    DateOfBirth = Convert.ToDateTime(dr["DateOfBirth"].ToString()),
                    AadharNumber = dr["AadharNumber"].ToString(),
                    AadharPhotoPath = dr["AadharPhotoPath"].ToString(),
                    PanNumber = dr["PanNumber"].ToString(),
                    PanCardPath = dr["PanCardPath"].ToString(),
                    Gender = dr["Gender"].ToString(),
                    Address = dr["Address"].ToString(),
                    City = dr["City"].ToString(),
                    State = dr["State"].ToString(),
                    Pincode = dr["Pincode"].ToString(),
                    Country = dr["Country"].ToString(),
                    FatherName = dr["FatherName"].ToString(),
                    MotherName = dr["MotherName"].ToString(),
                    MaritalStatus = dr["MaritalStatus"].ToString(),
                    SpouseName = dr["SpouseName"].ToString(),
                    SpouseAadharNumber = dr["SpouseAadharNumber"].ToString(),
                    SpouseAadharPhotoPath = dr["SpouseAadharPhotoPath"].ToString(),
                    SpousePanNumber = dr["SpousePanNumber"].ToString(),
                    SpousePanCardPath = dr["SpousePanCardPath"].ToString(),
                    AccountHolderName = dr["AccountHolderName"].ToString(),
                    AccountNumber = dr["AccountNumber"].ToString(),
                    IFSCCode = dr["IFSCCode"].ToString(),
                    BankName = dr["BankName"].ToString(),
                    BankStatementPath = dr["BankStatementPath"].ToString(),
                    SourceOfFundPath = dr["SourceOfFundPath"].ToString(),
                    SourceOfWealthPath = dr["SourceOfWealthPath"].ToString(),
                    AddressVerificationPath = dr["AddressVerificationPath"].ToString(),
                    DeclarationPath = dr["DeclarationPath"].ToString(),
                    CustomerUndertakePath = dr["CustomerUndertakePath"].ToString(),
                    GDPRPath = dr["GDPRPath"].ToString(),
                    AgreementPDFPath = dr["AgreementPDFPath"].ToString(),
                    VideoPath = dr["VideoPath"].ToString()
                });
            }

            return list;
        }

        public async Task<List<SignupModel>> GetRejectedUsers()
        {
            List<SignupModel> list = new();

            using SqlConnection con = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            string query = "SELECT * FROM UserSignup WHERE Status='Rejected' ORDER BY Id DESC";

            SqlCommand cmd = new SqlCommand(query, con);

            await con.OpenAsync();
            SqlDataReader dr = await cmd.ExecuteReaderAsync();

            while (await dr.ReadAsync())
            {
                list.Add(new SignupModel
                {
                    PageName = dr["PageName"].ToString(),
                    Email = dr["Email"].ToString(),
                    PhoneNumber = dr["PhoneNumber"].ToString(),
                    Status = dr["Status"].ToString(),


                    DateOfBirth = Convert.ToDateTime(dr["DateOfBirth"].ToString()),
                    AadharNumber = dr["AadharNumber"].ToString(),

                    AadharPhotoPath = dr["AadharPhotoPath"].ToString(),
                    PanNumber = dr["PanNumber"].ToString(),
                    PanCardPath = dr["PanCardPath"].ToString(),
                    Gender = dr["Gender"].ToString(),
                    Address = dr["Address"].ToString(),
                    City = dr["City"].ToString(),
                    State = dr["State"].ToString(),
                    Pincode = dr["Pincode"].ToString(),
                    Country = dr["Country"].ToString(),
                    FatherName = dr["FatherName"].ToString(),
                    MotherName = dr["MotherName"].ToString(),
                    MaritalStatus = dr["MaritalStatus"].ToString(),
                    SpouseName = dr["SpouseName"].ToString(),
                    SpouseAadharNumber = dr["SpouseAadharNumber"].ToString(),
                    SpouseAadharPhotoPath = dr["SpouseAadharPhotoPath"].ToString(),
                    SpousePanNumber = dr["SpousePanNumber"].ToString(),
                    SpousePanCardPath = dr["SpousePanCardPath"].ToString(),
                    AccountHolderName = dr["AccountHolderName"].ToString(),
                    AccountNumber = dr["AccountNumber"].ToString(),
                    IFSCCode = dr["IFSCCode"].ToString(),
                    BankName = dr["BankName"].ToString(),
                    BankStatementPath = dr["BankStatementPath"].ToString(),
                    SourceOfFundPath = dr["SourceOfFundPath"].ToString(),
                    SourceOfWealthPath = dr["SourceOfWealthPath"].ToString(),
                    AddressVerificationPath = dr["AddressVerificationPath"].ToString(),
                    DeclarationPath = dr["DeclarationPath"].ToString(),
                    CustomerUndertakePath = dr["CustomerUndertakePath"].ToString(),
                    GDPRPath = dr["GDPRPath"].ToString(),
                    AgreementPDFPath = dr["AgreementPDFPath"].ToString(),
                    RejectReason = dr["RejectReason"].ToString(),
                    VideoPath = dr["VideoPath"].ToString()
                    
                });
            }

            return list;
        }
    }
}
