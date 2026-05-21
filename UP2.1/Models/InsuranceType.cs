namespace InsuranceApp
{
    public class InsuranceType
    {
        public int Id { get; set; }
        public string TypeCode { get; set; }
        public string TypeName { get; set; }
        public string Description { get; set; }
        public decimal? BaseRate { get; set; }
        public bool IsActive { get; set; }

        public InsuranceType()
        {
            TypeCode = "";
            TypeName = "";
            Description = "";
        }

        public override string ToString()
        {
            return TypeName;
        }
    }
}