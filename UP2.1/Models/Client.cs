using System;

namespace InsuranceApp
{
    public class Client
    {
        public int Id { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Patronymic { get; set; }
        public DateTime? BirthDate { get; set; }
        public string PassportSeries { get; set; }
        public string PassportNumber { get; set; }
        public string PassportIssuedBy { get; set; }
        public DateTime? PassportIssueDate { get; set; }
        public string Inn { get; set; }
        public string Snils { get; set; }
        public string Phone { get; set; }
        public string PhoneSecondary { get; set; }
        public string Email { get; set; }
        public string AddressRegister { get; set; }
        public string AddressActual { get; set; }
        public int? CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int? AgentId { get; set; }
        public string AgentName { get; set; }
        public DateTime RegistrationDate { get; set; }
        public bool IsVerified { get; set; }
        public string Notes { get; set; }

        public string FullName
        {
            get { return LastName + " " + FirstName + (string.IsNullOrEmpty(Patronymic) ? "" : " " + Patronymic); }
        }

        public Client()
        {
            LastName = "";
            FirstName = "";
            Patronymic = "";
            PassportSeries = "";
            PassportNumber = "";
            PassportIssuedBy = "";
            Inn = "";
            Snils = "";
            Phone = "";
            PhoneSecondary = "";
            Email = "";
            AddressRegister = "";
            AddressActual = "";
            Notes = "";
        }
    }
}