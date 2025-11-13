using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerMaintenance
{
    public class WholesaleCustomer : Customer
    {
        public WholesaleCustomer()
        {
            this.FirstName = string.Empty;
            this.LastName = string.Empty;
            this.Email = string.Empty;
            this.Company = string.Empty;
        }

        public WholesaleCustomer(string firstName, string lastName, string email, string company) : base(firstName, lastName, email) => this.Company = company;

        public string Company { get; set; }

        public override string GetDisplayText()
        {
            var displayText = base.GetDisplayText() + " (" + Company + ")";
            return displayText;
        }
    }
}
