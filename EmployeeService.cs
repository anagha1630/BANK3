using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BankModel;

namespace BankService
{
        public class EmployeeService
        {
            private readonly bankdbEntities db;

            public EmployeeService(bankdbEntities context)
            {
                db = context;
            }

            public Savings_Account AddSavingsAccount(int customerId, decimal balance)
            {
                var account = new Savings_Account
                {
                    C_ID = customerId,
                    BALANCE = balance
                };
                db.Savings_Account.Add(account);
                db.SaveChanges();
                return account;
            }

            public Fixed_Deposit_Account AddFDAccount(int customerId, DateTime startDate, DateTime endDate, decimal amount)
            {
                decimal years = (decimal)(endDate - startDate).TotalDays / 365;
                decimal roi = years <= 1 ? 6 : years <= 2 ? 7 : 8;

                var fd = new Fixed_Deposit_Account
                {
                    C_ID = customerId,
                    START_DATE = startDate,
                    END_DATE = endDate,
                    AMOUNT = amount,
                    FD_ROI = roi,
                    STATUS = "Active"
                };
                db.Fixed_Deposit_Account.Add(fd);
                db.SaveChanges();
                return fd;
            }

            public (bool Success, string Message) CreateLoanAccount(int customerId, decimal loanAmount, DateTime startDate, int tenure)
            {
                var customer = db.Customers.Find(customerId);
                if (customer == null) return (false, "Customer not found.");

                decimal roi = loanAmount <= 500000 ? 10 : loanAmount <= 1000000 ? 9.5m : 9;
                decimal emi = loanAmount / tenure;

                if (emi > customer.C_SALARY * 0.6m)
                    return (false, "EMI cannot exceed 60% of salary.");

                var loan = new Home_Loan_Account
                {
                    C_ID = customerId,
                    LOAN_AMOUNT = loanAmount,
                    START_DATE = startDate,
                    TENURE = tenure,
                    LN_ROI = roi,
                    EMI = emi,
                    STATUS = "Active"
                };
                db.Home_Loan_Account.Add(loan);
                db.SaveChanges();
                return (true, $"Loan account created successfully. ROI: {roi}% EMI: ₹{emi:N2}");
            }

            public string CloseAccount(string pan)
            {
                var customer = db.Customers.FirstOrDefault(c => c.C_PAN == pan);
                if (customer == null) return "Customer not found.";

                var account = db.Savings_Account.FirstOrDefault(a => a.C_ID == customer.ID);
                if (account == null) return "No savings account found.";

                db.Savings_Account.Remove(account);
                db.Customers.Remove(customer);
                db.SaveChanges();
                return $"Account closed for {customer.C_NAME} ({pan}).";
            }
        }
    }
