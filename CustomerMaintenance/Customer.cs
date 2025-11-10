namespace CustomerMaintenance
{
    public class Customer
    {
        private string firstName = "";
        private string lastName = "";
        private string email = "";

        public Customer() { }

        public Customer(string firstName, string lastName, string email) =>
            (this.FirstName, this.LastName, this.Email) = (firstName, lastName, email);

        public string FirstName 
        { 
            get => firstName; 
            set
            {
                if (value.Length > 30)
                {
                    throw new ArgumentException(
                        "Maximum length of first name is 30 characters.");
                }
                firstName = value;
            } 
        }

        public string LastName 
        { 
            get => lastName; 
            set
            {
                if (value.Length > 30)
                {
                    throw new ArgumentException(
                        "Maximum length of last name is 30 characters.");
                }
                lastName = value;
            }
        }

        public string Email 
        { 
            get => email; 
            set
            {
                if (value.Length > 30)
                {
                    throw new ArgumentException(
                        "Maximum length of email address is 30 characters.");
                }
                email = value;
            }
        }

        public virtual string GetDisplayText() => $"{FirstName} {LastName}, {Email}";
    }
    
   public class WholesaleCustomer : Customer
    {
        public WholesaleCustomer() { }

        public WholesaleCustomer(string firstName, string lastName, string email, string company) : base(firstName, lastName, email) => Company = company;

        public string Company { get; set; } = "";

        public override string GetDisplayText() => $"{base.GetDisplayText()}, Company {Company}";
    }

    public class RetailCustomer : Customer
    {
        public RetailCustomer() { }

        public RetailCustomer(string firstName, string lastName, string email, string homePhone) : base(firstName, lastName, email) => HomePhone = homePhone;

        public string HomePhone { get; set; } = "";

        public override string GetDisplayText() => $"{base.GetDisplayText()}, HomePhone {HomePhone}";
    }

}
