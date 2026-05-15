namespace Gencubinex.Models
{
    public class MessageModel
    {
        public int Id { get; set; }

        public string SenderEmail { get; set; }

        public string ReceiverEmail { get; set; }

        public string Subject { get; set; }

        public string MessageBody { get; set; }

        public string MailType { get; set; }

        public bool IsRead { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
