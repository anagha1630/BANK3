using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankModel.ViewModel
{
    public class FDAccountViewModel
    {

        public int CustomerId { get; set; }  // Make sure this property exists

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Amount { get; set; }
        public decimal FdRoi { get; set; }
        public string Status { get; set; }
    }
}


