using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BankService;
using BankModel;

namespace BankService
{
        public class ManagerService
        {

            private readonly bankdbEntities db;

            public ManagerService(bankdbEntities context)
            {
                db = context;
            }

            public Customer GetCustomerByPan(string pan)

            {

                return db.Customers.FirstOrDefault(c => c.C_PAN == pan);

            }


            public Customer AddCustomer(Customer customer)
            {
                db.Customers.Add(customer);
                db.SaveChanges();
                return customer;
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

            public Home_Loan_Account AddLoanAccount(int customerId, decimal loanAmount, DateTime startDate, int tenure, decimal roi, decimal emi, string status)
            {
                var loanAccount = new Home_Loan_Account
                {
                    C_ID = customerId,
                    LOAN_AMOUNT = loanAmount,
                    START_DATE = startDate,
                    TENURE = tenure,
                    LN_ROI = roi,
                    EMI = emi,
                    STATUS = status
                };
                db.Home_Loan_Account.Add(loanAccount);
                db.SaveChanges();
                return loanAccount;
            }



            public Fixed_Deposit_Account AddFDAccount(int customerId, DateTime startDate, DateTime endDate, decimal amount, decimal fdRoi, string status)
            {
                var fdAccount = new Fixed_Deposit_Account
                {
                    C_ID = customerId,
                    START_DATE = startDate,
                    END_DATE = endDate,
                    AMOUNT = amount,
                    FD_ROI = fdRoi,
                    STATUS = status
                };

                db.Fixed_Deposit_Account.Add(fdAccount);
                db.SaveChanges();

                return fdAccount;
            }

            public string CloseAccount(string pan)
            {
                using (var db = new bankdbEntities())
                {
                    if (string.IsNullOrWhiteSpace(pan))
                        return "PAN number is required.";

                    var customer = db.Customers.FirstOrDefault(c => c.C_PAN == pan);
                    if (customer == null)
                        return $"No customer found with PAN: {pan}";

                    var account = db.Savings_Account.FirstOrDefault(a => a.C_ID == customer.ID);
                    if (account == null)
                        return $"No savings account found for customer with PAN: {pan}";
                    var login = db.Logins.FirstOrDefault(l => l.Reference_ID == customer.C_ID && l.ROLE == "Customer");
                    if (login != null)
                    {
                        db.Logins.Remove(login);

                    }
                    db.Customers.Remove(customer);
                    db.Savings_Account.Remove(account);
                    db.SaveChanges();


                    return $"Savings account {account.SA_ACCOUNT_ID} for customer {customer.C_NAME} has been closed successfully.";
                }


            }



        }
    }


