using System;

namespace InsuranceApp
{
    public class InsuranceCase
    {
        public int Id { get; set; }
        public string CaseNumber { get; set; }
        public int PolicyId { get; set; }
        public string PolicyNumber { get; set; }
        public string ClientName { get; set; }
        public DateTime EventDate { get; set; }
        public string EventLocation { get; set; }
        public string EventDescription { get; set; }
        public string EventType { get; set; }
        public decimal? DamageAmount { get; set; }
        public decimal? RequestedAmount { get; set; }
        public decimal? ApprovedAmount { get; set; }
        public decimal? PayoutAmount { get; set; }
        public string CaseStatus { get; set; }
        public string RejectionReason { get; set; }
        public string[] AttachedDocuments { get; set; }
        public DateTime RegistrationDate { get; set; }
        public DateTime? ReviewStartDate { get; set; }
        public DateTime? DecisionDate { get; set; }
        public DateTime? PayoutDate { get; set; }
        public int? HandledBy { get; set; }
        public string HandlerName { get; set; }
        public string Notes { get; set; }

        public InsuranceCase()
        {
            CaseNumber = "";
            PolicyNumber = "";
            ClientName = "";
            EventLocation = "";
            EventDescription = "";
            EventType = "";
            CaseStatus = "registered";
            RejectionReason = "";
            AttachedDocuments = new string[0];
            Notes = "";
            HandlerName = "";
        }
    }
}