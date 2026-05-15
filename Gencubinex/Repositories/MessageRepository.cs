using Gencubinex.Models;
using Microsoft.Data.SqlClient;
using SendGrid;
using SendGrid.Helpers.Mail;
using static System.Net.WebRequestMethods;

namespace Gencubinex.Repositories
{
    public class MessageRepository : IMessageRepository
    {
        private readonly IConfiguration _config;

        public MessageRepository(IConfiguration config)
        {
            _config = config;
        }

        // SEND MESSAGE
        public async Task SendMessage(MessageModel model)
        {
            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            string query = @"
INSERT INTO Messages
(SenderEmail, ReceiverEmail, Subject, MessageBody,
 MailType, IsRead, CreatedBy, CreatedDate)

VALUES
(@SenderEmail, @ReceiverEmail, @Subject, @MessageBody,
 @MailType, 0, @CreatedBy, GETDATE())";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@SenderEmail", model.SenderEmail);
            cmd.Parameters.AddWithValue("@ReceiverEmail", model.ReceiverEmail);
            cmd.Parameters.AddWithValue("@Subject", model.Subject);
            cmd.Parameters.AddWithValue("@MessageBody", model.MessageBody);
            cmd.Parameters.AddWithValue("@MailType", model.MailType);
            cmd.Parameters.AddWithValue("@CreatedBy", model.CreatedBy);

            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();

var apiKey = builder.Configuration["SendGrid:ApiKey"];
          
            var client = new SendGridClient(apiKey);

            var from = new EmailAddress("dkshreeblocktech@gmail.com", model.SenderEmail);
            var to = new EmailAddress(model.ReceiverEmail);

            var subject = model.Subject;
            var plainTextContent = model.MessageBody;

            var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, null);

            await client.SendEmailAsync(msg);
        }

        // INBOX
        public async Task<List<MessageModel>> GetInbox(string email)
        {
            List<MessageModel> list = new();

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            string query = @"
SELECT * FROM Messages
WHERE ReceiverEmail=@email
AND MailType='Inbox'
ORDER BY Id DESC";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@email", email);

            await con.OpenAsync();

            SqlDataReader dr = await cmd.ExecuteReaderAsync();

            while (await dr.ReadAsync())
            {
                list.Add(new MessageModel
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    SenderEmail = dr["SenderEmail"].ToString(),
                    ReceiverEmail = dr["ReceiverEmail"].ToString(),
                    Subject = dr["Subject"].ToString(),
                    MessageBody = dr["MessageBody"].ToString(),
                    MailType = dr["MailType"].ToString(),
                    IsRead = Convert.ToBoolean(dr["IsRead"]),
                    CreatedBy = dr["CreatedBy"].ToString(),
                    CreatedDate = Convert.ToDateTime(dr["CreatedDate"])
                });
            }

            return list;
        }

        // SENT
        public async Task<List<MessageModel>> GetSent(string email)
        {
            List<MessageModel> list = new();

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            string query = @"
SELECT * FROM Messages
WHERE SenderEmail=@email
AND MailType='Sent'
ORDER BY Id DESC";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@email", email);

            await con.OpenAsync();

            SqlDataReader dr = await cmd.ExecuteReaderAsync();

            while (await dr.ReadAsync())
            {
                list.Add(new MessageModel
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    SenderEmail = dr["SenderEmail"].ToString(),
                    ReceiverEmail = dr["ReceiverEmail"].ToString(),
                    Subject = dr["Subject"].ToString(),
                    MessageBody = dr["MessageBody"].ToString(),
                    MailType = dr["MailType"].ToString(),
                    IsRead = Convert.ToBoolean(dr["IsRead"]),
                    CreatedBy = dr["CreatedBy"].ToString(),
                    CreatedDate = Convert.ToDateTime(dr["CreatedDate"])
                });
            }

            return list;
        }

    
        // TRASH
        public async Task<List<MessageModel>> GetTrash(string email)
        {
            List<MessageModel> list = new();

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            string query = @"
SELECT * FROM Messages
WHERE SenderEmail=@email
AND MailType='Trash'
ORDER BY Id DESC";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@email", email);

            await con.OpenAsync();

            SqlDataReader dr = await cmd.ExecuteReaderAsync();

            while (await dr.ReadAsync())
            {
                list.Add(new MessageModel
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    SenderEmail = dr["SenderEmail"].ToString(),
                    ReceiverEmail = dr["ReceiverEmail"].ToString(),
                    Subject = dr["Subject"].ToString(),
                    MessageBody = dr["MessageBody"].ToString(),
                    MailType = dr["MailType"].ToString(),
                    IsRead = Convert.ToBoolean(dr["IsRead"]),
                    CreatedBy = dr["CreatedBy"].ToString(),
                    CreatedDate = Convert.ToDateTime(dr["CreatedDate"])
                });
            }

            return list;
        }

        // MOVE TRASH
        public async Task MoveToTrash(int id)
        {
            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            string query =
                "UPDATE Messages SET MailType='Trash' WHERE Id=@id";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@id", id);

            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        // MARK READ
        public async Task MarkAsRead(int id)
        {
            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            string query =
                "UPDATE Messages SET IsRead=1 WHERE Id=@id";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@id", id);

            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }


        // DRAFT
        public async Task<int> MoveToTrash1(int id)
        {
            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            string query = @"
        UPDATE Messages
        SET MailType = 'Trash'
        WHERE Id = @Id
    ";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Id", id);

            await con.OpenAsync();

            return await cmd.ExecuteNonQueryAsync();
        }

        public async Task<List<MessageModel>> GetDrafts(string email)
        {
            List<MessageModel> list = new();

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            string query = @"
    SELECT * FROM Messages
    WHERE SenderEmail = @Email
    AND MailType = 'Draft'
    ORDER BY Id DESC";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Email", email);

            await con.OpenAsync();

            SqlDataReader dr = await cmd.ExecuteReaderAsync();

            while (await dr.ReadAsync())
            {
                list.Add(new MessageModel
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    SenderEmail = dr["SenderEmail"].ToString(),
                    ReceiverEmail = dr["ReceiverEmail"].ToString(),
                    Subject = dr["Subject"].ToString(),
                    MessageBody = dr["MessageBody"].ToString(),
                    MailType = dr["MailType"].ToString(),
                    IsRead = Convert.ToBoolean(dr["IsRead"]),
                    CreatedDate = Convert.ToDateTime(dr["CreatedDate"])
                });
            }

            return list;
        }
    }

}
