using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Gencubinex.Models
{
    public class SignupModel
    {
        public string? PageName { get; set; }

        [Required]
        public string? Email { get; set; }

        [Required]
        public string? Password { get; set; }

        public string? PhoneNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }

        // 🔹 Aadhar
        public string? AadharNumber { get; set; }
        public string? AadharPhotoPath { get; set; }
        public IFormFile? AadharPhoto { get; set; }

        // 🔹 PAN
        public string? PanNumber { get; set; }
        public string? PanCardPath { get; set; }
        public IFormFile? PanCard { get; set; }

        // 🔹 Personal Details
        public string? Gender { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Pincode { get; set; }
        public string? Country { get; set; }

        public string? FatherName { get; set; }
        public string? MotherName { get; set; }
        public string? MaritalStatus { get; set; }

        // 🔹 Spouse (Optional)
        public string? SpouseName { get; set; }
        public string? SpouseAadharNumber { get; set; }
        public string? SpouseAadharPhotoPath { get; set; }
        public IFormFile? SpouseAadharPhoto { get; set; }

        public string? SpousePanNumber { get; set; }
        public string? SpousePanCardPath { get; set; }
        public IFormFile? SpousePanCard { get; set; }

        // 🔹 Bank Details
        public string? AccountHolderName { get; set; }
        public string? AccountNumber { get; set; }
        public string? IFSCCode { get; set; }
        public string? BankName { get; set; }

        // 🔹 Documents
        public string? BankStatementPath { get; set; }
        public IFormFile? BankStatement { get; set; }

        public string? SourceOfFundPath { get; set; }
        public IFormFile? SourceOfFund { get; set; }

        public string? SourceOfWealthPath { get; set; }
        public IFormFile? SourceOfWealth { get; set; }

        public string? AddressVerificationPath { get; set; }
        public IFormFile? AddressVerification { get; set; }

        public string? DeclarationPath { get; set; }
        public IFormFile? Declaration { get; set; }

        public string? CustomerUndertakePath { get; set; }
        public IFormFile? CustomerUndertake { get; set; }

        public string? GDPRPath { get; set; }
        public IFormFile? GDPR { get; set; }

        public string? AgreementPDFPath { get; set; }
        public IFormFile? AgreementPDF { get; set; }

        // 🔹 Video Upload
        public string? VideoPath { get; set; }
        public string? Status { get; set; }
        public string? RejectReason { get; set; }
        public IFormFile? VideoFile { get; set; }
    }
}