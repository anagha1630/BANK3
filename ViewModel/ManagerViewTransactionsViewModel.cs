using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankModel.ViewModel
{
    public class ManagerViewTransactionsViewModel
    {
        public List<Savings_Transaction> SavingsTransactions { get; set; }
        public List<Fixed_Deposit_Transaction> FDTransactions { get; set; }
        public List<Loan_Transaction> LoanTransactions { get; set; }
    }
}
