namespace Gencubinex.Models
{
    public class OrderModel
    {

        //Cointype start
        public int Id { get; set; }
        public string CoinType { get; set; }
        public decimal Latest { get; set; }
        public decimal Last { get; set; }
        public decimal ChangeValue { get; set; }
        public DateTime CreatedDate { get; set; }
        //Cointype end


        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public string Type { get; set; }

        public decimal OrderValueUSDT { get; set; }
        public decimal OrderValueINR { get; set; }

        public decimal TotalVolumeUSDT { get; set; }
        public decimal TotalVolumeINR { get; set; }

        public decimal ServiceCharge { get; set; }
        public decimal TaxPaid { get; set; }

        public decimal FeeINR { get; set; }
        public string TxnId { get; set; }

    }
}
