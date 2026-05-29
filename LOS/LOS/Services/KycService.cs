using LOS.Data;
using LOS.Interfaces;
using LOS.Models;
using LOS.ViewModels;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LOS.Services
{
    public class KycService : IKycService
    {
        private ApplicationDbContext db;
        private IEmailSender emailSender;

        private readonly string[] allowedExtensions = { ".pdf", ".jpg" };
        private const long MaxFileSize = 5 * 1024 * 1024;

        public KycService(ApplicationDbContext db, IEmailSender emailSender)
        {
            this.db = db;
            this.emailSender = emailSender;
        }

        public KycUploadViewModel GetUploadPageData(int customerId, string? documentType)
        {
            var availableTypes = GetAvailableDocumentTypes(customerId);

            return new KycUploadViewModel
            {
                DocumentType = availableTypes.Contains(documentType ?? "") ? documentType : availableTypes.FirstOrDefault(),
                AvailableDocumentTypes = availableTypes,
                ExistingDocuments = GetExistingDocuments(customerId)
            };
        }

        public bool UploadDocument(int customerId, KycUploadViewModel model, string webRootPath, out string message)
        {
            if (string.IsNullOrWhiteSpace(model.DocumentType))
            {
                message = "Please select document type.";
                return false;
            }

            if (model.DocumentFile == null || model.DocumentFile.Length == 0)
            {
                message = "Please select file.";
                return false;
            }

            if (model.DocumentFile.Length > MaxFileSize)
            {
                message = "File size cannot exceed 5 MB.";
                return false;
            }

            var extension = Path.GetExtension(model.DocumentFile.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                message = "Only PDF, JPG files are allowed.";
                return false;
            }

            var availableTypes = GetAvailableDocumentTypes(customerId);

            if (!availableTypes.Contains(model.DocumentType))
            {
                message = "This document is locked. Only rejected or not uploaded documents can be uploaded.";
                return false;
            }

            var uploadFolder = Path.Combine(webRootPath, "uploads", "kyc", customerId.ToString());

            Directory.CreateDirectory(uploadFolder);

            var safeDocumentName = model.DocumentType.Replace(" ", "-").ToLower();

            var fileName = safeDocumentName + "-" + Guid.NewGuid().ToString("N") + extension;

            var physicalPath = Path.Combine(uploadFolder, fileName);

            using (var stream = new FileStream(physicalPath, FileMode.Create))
            {
                model.DocumentFile.CopyTo(stream);
            }

            string relativePath = "/uploads/kyc/" + customerId + "/" + fileName;

            var document = db.KYCDocuments.FirstOrDefault(x => x.CustomerId == customerId);

            if (document == null)
            {
                document = new KYCDocument
                {
                    CustomerId = customerId
                };

                db.KYCDocuments.Add(document);
            }

            SetDocumentColumns(document,model.DocumentType,relativePath,model.DocumentFile.FileName,DateTime.Now);
            db.SaveChanges();
            message = "KYC document uploaded successfully. Verification status is pending.";
            return true;
        }

        public List<OfficerKycListItemViewModel> GetKycReviewList(string? dateFilter)
        {
            var customers = db.Customers.Include(x => x.KYCDocument).Where(x => x.Role == "Customer").ToList();

            DateTime today = DateTime.Today;

            if (dateFilter == "Today")
            {
                customers = customers.Where(x => x.CreatedAt.Date == today).ToList();
            }
            else if (dateFilter == "Last7Days")
            {
                DateTime last7Days = today.AddDays(-7);

                customers = customers.Where(x => x.CreatedAt >= last7Days).ToList();
            }
            else if (dateFilter == "ThisMonth")
            {
                customers = customers.Where(x =>x.CreatedAt.Month == today.Month && x.CreatedAt.Year == today.Year).ToList();
            }
            else if (dateFilter == "LastMonth")
            {
                DateTime lastMonth = today.AddMonths(-1);
                customers = customers.Where(x =>x.CreatedAt.Month == lastMonth.Month && x.CreatedAt.Year == lastMonth.Year).ToList();
            }

            var list = new List<OfficerKycListItemViewModel>();

            foreach (var customer in customers)
            {
                var document = customer.KYCDocument?.FirstOrDefault();
                var statuses = BuildKycStatusItems(document);

                list.Add(new OfficerKycListItemViewModel
                {
                    CustomerId = customer.CustomerId,
                    CustomerName = customer.FirstName + " " + customer.LastName,
                    Email = customer.Email,
                    PhoneNumber = customer.Mobile,
                    UploadedCount = statuses.Count(x => x.VerificationStatus != "Not Uploaded"),
                    PendingCount = statuses.Count(x => x.VerificationStatus == "Pending"),
                    ApprovedCount = statuses.Count(x => x.VerificationStatus == "Approved"),
                    RejectedCount = statuses.Count(x => x.VerificationStatus == "Rejected")
                });
            }

            return list;
        }

        public OfficerKycDetailsViewModel? GetKycDetails(int customerId)
        {
            var customer = db.Customers.Include(x => x.KYCDocument).FirstOrDefault(x => x.CustomerId == customerId);

            if (customer == null)
            {
                return null;
            }

            var document = customer.KYCDocument?.FirstOrDefault();

            var model = new OfficerKycDetailsViewModel
            {
                Customer = customer,
                Documents = BuildKycStatusItems(document)
            };

            return model;
        }

        public bool UpdateSelectedKycDocuments(int customerId, string[] documentTypes, string status, out string message, string? rejectionReason)
        {
            if (documentTypes == null || documentTypes.Length == 0)
            {
                message = "Please select at least one document.";
                return false;
            }

            var document = db.KYCDocuments.FirstOrDefault(x => x.CustomerId == customerId);

            if (document == null)
            {
                message = "KYC document record not found.";
                return false;
            }

            var updatedTypes = new List<string>();

            foreach (var documentType in documentTypes.Distinct())
            {
                if (SetDocumentStatus(document, documentType, status, rejectionReason))
                {
                    updatedTypes.Add(documentType);
                }
            }

            db.SaveChanges();

            var customer = db.Customers.FirstOrDefault(x => x.CustomerId == customerId);

            if (customer != null)
            {
                try
                {
                    if (status == "Rejected")
                    {
                        emailSender.SendEmail(
                            customer.Email,
                            "LOS KYC application rejected",
                            BuildKycRejectedEmail(customer.FirstName, updatedTypes)
                        );
                        message = "Rejected: " + string.Join(", ", updatedTypes) + ". Email sent to customer.";
                    }
                    else
                    {
                        emailSender.SendEmail(
                            customer.Email,
                            "LOS KYC documents approved",
                            BuildKycApprovedEmail(customer.FirstName, updatedTypes)
                        );
                        message = "Approved: " + string.Join(", ", updatedTypes) + ". Email sent to customer.";
                    }
                }
                catch
                {
                    message = string.Join(", ", updatedTypes)
                        + " marked as "
                        + status
                        + ", but email notification could not be sent. Check SMTP settings.";
                }
            }
            else
            {
                message = "Selected documents marked as " + status + ".";
            }

            return true;
        }

        public bool IsKycFullyApproved(int customerId)
        {
            var document = db.KYCDocuments.FirstOrDefault(x => x.CustomerId == customerId);

            if (document == null)
            {
                return false;
            }

            return document.AadhaarVerificationStatus == "Approved"
                && document.PanVerificationStatus == "Approved"
                && document.SalarySlipVerificationStatus == "Approved";
        }

        private List<string> GetAvailableDocumentTypes(int customerId)
        {
            var document = db.KYCDocuments.FirstOrDefault(x => x.CustomerId == customerId);

            var items = BuildKycStatusItems(document);

            if (!items.Any())
            {
                return new List<string>
                {
                    "Aadhaar",
                    "PAN",
                    "Salary Slip"
                };
            }

            return items.Where(x => x.VerificationStatus == "Not Uploaded" || x.VerificationStatus == "Rejected")
                .Select(x => x.DocumentType).ToList();
        }

        private List<KycDocumentStatusViewModel> GetExistingDocuments(int customerId)
        {
            var document = db.KYCDocuments.FirstOrDefault(x => x.CustomerId == customerId);
            return BuildKycStatusItems(document);
        }

        private void SetDocumentColumns(KYCDocument document,string documentType,string filePath,string originalFileName,DateTime uploadedOn)
        {
            if (documentType == "Aadhaar")
            {
                document.AadhaarFilePath = filePath;
                document.AadhaarOriginalFileName = originalFileName;
                document.AadhaarUploadedOn = uploadedOn;
                document.AadhaarVerificationStatus = "Pending";
            }
            else if (documentType == "PAN")
            {
                document.PanFilePath = filePath;
                document.PanOriginalFileName = originalFileName;
                document.PanUploadedOn = uploadedOn;
                document.PanVerificationStatus = "Pending";
            }
            else if (documentType == "Salary Slip")
            {
                document.SalarySlipFilePath = filePath;
                document.SalarySlipOriginalFileName = originalFileName;
                document.SalarySlipUploadedOn = uploadedOn;
                document.SalarySlipVerificationStatus = "Pending";
            }
        }

        private bool SetDocumentStatus(KYCDocument document, string documentType, string status, string? rejectionReason)
        {
            if (documentType == "Aadhaar")
            {
                document.AadhaarVerificationStatus = status;
                document.AadhaarRejectionReason = status == "Rejected" ? rejectionReason : null;
                return true;
            }
            else if (documentType == "PAN")
            {
                document.PanVerificationStatus = status;
                document.PanRejectionReason = status == "Rejected" ? rejectionReason : null;
                return true;
            }
            else if (documentType == "Salary Slip")
            {
                document.SalarySlipVerificationStatus = status;
                document.SalarySlipRejectionReason = status == "Rejected" ? rejectionReason : null;
                return true;
            }

            return false;
        }

        private List<KycDocumentStatusViewModel> BuildKycStatusItems(KYCDocument? document)
        {
            if (document == null)
            {
                return new List<KycDocumentStatusViewModel>
                {
                    new KycDocumentStatusViewModel { DocumentType = "Aadhaar" },
                    new KycDocumentStatusViewModel { DocumentType = "PAN" },
                    new KycDocumentStatusViewModel { DocumentType = "Salary Slip" }
                };
            }

            return new List<KycDocumentStatusViewModel>
            {
                new KycDocumentStatusViewModel
                {
                    DocumentId = document.DocumentId,
                    CustomerId = document.CustomerId,
                    DocumentType = "Aadhaar",
                    FilePath = document.AadhaarFilePath,
                    OriginalFileName = document.AadhaarOriginalFileName,
                    VerificationStatus = document.AadhaarVerificationStatus,
                    UploadedOn = document.AadhaarUploadedOn,
                    RejectionReason = document.AadhaarRejectionReason
                },

                new KycDocumentStatusViewModel
                {
                    DocumentId = document.DocumentId,
                    CustomerId = document.CustomerId,
                    DocumentType = "PAN",
                    FilePath = document.PanFilePath,
                    OriginalFileName = document.PanOriginalFileName,
                    VerificationStatus = document.PanVerificationStatus,
                    UploadedOn = document.PanUploadedOn,
                    RejectionReason = document.PanRejectionReason
                },

                new KycDocumentStatusViewModel
                {
                    DocumentId = document.DocumentId,
                    CustomerId = document.CustomerId,
                    DocumentType = "Salary Slip",
                    FilePath = document.SalarySlipFilePath,
                    OriginalFileName = document.SalarySlipOriginalFileName,
                    VerificationStatus = document.SalarySlipVerificationStatus,
                    UploadedOn = document.SalarySlipUploadedOn,
                    RejectionReason = document.SalarySlipRejectionReason
                }
            };
        }

        private string BuildKycApprovedEmail(string customerName, List<string> approvedDocumentTypes)
        {
            return $@"Hello {customerName},

            Your following KYC document(s) have been approved:
            {string.Join(", ", approvedDocumentTypes)}

            Please sign in to your customer dashboard to view your KYC document status.

            Regards,
            LOS Team";
        }

        private string BuildKycRejectedEmail(string customerName, List<string> rejectedDocumentTypes)
        {
            return $@"Hello {customerName},

            Your KYC application has been rejected because the following document(s) need to be uploaded again:
            {string.Join(", ", rejectedDocumentTypes)}

            Please sign in to your customer dashboard and upload only the rejected document(s).

            Regards,
            LOS Team";
        }

        public bool IsCibilGenerated(int customerId)
        {
            var data =db.CibilReports.Any(x => x.CustomerId == customerId);
            return data;
        }

        public bool IsCibilOutdated(int customerId)
        {
            var customer = db.Customers.FirstOrDefault(x => x.CustomerId == customerId);
            var cibil = db.CibilReports.FirstOrDefault(x => x.CustomerId == customerId);
            return cibil != null && customer != null &&customer.ModifiedAt != null && customer.ModifiedAt > cibil.CheckDate;
        }

        public bool IsEligible(int customerId)
        {
            var eligibility = db.EligibilityResults.FirstOrDefault(x => x.CustomerId == customerId);
            return eligibility != null && eligibility.IsEligible == true;
        }

        public bool IsScoreCardGenerated(int customerId)
        {
            var data = db.ScoreCards.Any(x => x.CustomerId == customerId);
            return data;
        }

        public CibilReport? GetCibilReport(int customerId)
        {
            var data = db.CibilReports.FirstOrDefault(x => x.CustomerId == customerId);
            return data;
        }

        public EligibilityResult? GetEligibilityResult(int customerId)
        {
            var data = db.EligibilityResults.FirstOrDefault(x => x.CustomerId == customerId);
            return data;
        }

        public ScoreCard? GetScoreCard(int customerId)
        {
            var data= db.ScoreCards.FirstOrDefault(x => x.CustomerId == customerId);
            return data;
        }
    }
}