using System;

namespace InsuranceApp
{
    public class Policy
    {
        public int Id { get; set; }
        public string PolicyNumber { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public int? InsuranceTypeId { get; set; }
        public string InsuranceTypeName { get; set; }
        public int? CompanyId { get; set; }
        public string CompanyName { get; set; }
        public int? AgentId { get; set; }
        public string AgentName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int GracePeriodDays { get; set; }
        public decimal PremiumAmount { get; set; }
        public decimal InsuranceAmount { get; set; }
        public decimal FranchiseAmount { get; set; }
        public decimal? CommissionAmount { get; set; }
        public string PaymentFrequency { get; set; }
        public string PaymentStatus { get; set; }
        public string PolicyStatus { get; set; }
        public string CancellationReason { get; set; }
        public string PolicyFilePath { get; set; }
        public bool EPolicySigned { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public bool IsExpired
        {
            get { return DateTime.Today > EndDate; }
        }

        public int DaysToExpire
        {
            get { return (EndDate - DateTime.Today).Days; }
        }

        public Policy()
        {
            PolicyNumber = "";
            ClientName = "";
            InsuranceTypeName = "";
            CompanyName = "";
            PaymentFrequency = "single";
            PaymentStatus = "pending";
            PolicyStatus = "active";
            CancellationReason = "";
            PolicyFilePath = "";
        }
    }
}