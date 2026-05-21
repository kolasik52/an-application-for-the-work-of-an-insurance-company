namespace InsuranceApp
{
    public class InsuranceCompany
    {
        public int Id { get; set; }
        public string CompanyName { get; set; }
        public string Inn { get; set; }
        public string LicenseNumber { get; set; }
        public decimal? Rating { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
        public string Address { get; set; }
        public bool IsPartner { get; set; }

        public InsuranceCompany()
        {
            CompanyName = "";
            Inn = "";
            LicenseNumber = "";
            Phone = "";
            Email = "";
            Website = "";
            Address = "";
        }

        public override string ToString()
        {
            return CompanyName;
        }
    }
}