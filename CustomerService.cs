using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BankModel;
using BankService;
using System.Data.Entity;

namespace BankService
{

        public class CustomerService
        {
            private readonly bankdbEntities _context;

            public CustomerService(bankdbEntities context)
            {
                _context = context;
            }

            public static string TempMessage = "";


            public bool Deposit(string customerId, decimal amount)
            {
                System.Diagnostics.Debug.WriteLine("===== Deposit Service Called =====");
                System.Diagnostics.Debug.WriteLine("customerId (string): " + customerId);
                System.Diagnostics.Debug.WriteLine("amount: " + amount);

                try
                {
                    if (string.IsNullOrWhiteSpace(customerId) || amount <= 0)
                    {
                        System.Diagnostics.Debug.WriteLine("Invalid inputs (null id or amount <= 0)");
                        return false;
                    }


                    var customer = _context.Customers.FirstOrDefault(c => c.C_ID == customerId);
                    if (customer == null)
                    {
                        System.Diagnostics.Debug.WriteLine("Customer not found for C_ID = " + customerId);
                        return false;
                    }

                    System.Diagnostics.Debug.WriteLine("Found Customer.ID (numeric): " + customer.ID);


                    var savingsAccount = _context.Savings_Account
                                                 .Include("Savings_Transaction")
                                                 .FirstOrDefault(sa => sa.C_ID == customer.ID);

                    if (savingsAccount == null)
                    {
                        System.Diagnostics.Debug.WriteLine("Savings account not found for Customer.ID = " + customer.ID);
                        return false;
                    }

                    System.Diagnostics.Debug.WriteLine("Found Savings Account ID = " + savingsAccount.ID);


                    savingsAccount.BALANCE = savingsAccount.BALANCE.GetValueOrDefault() + amount;
                    System.Diagnostics.Debug.WriteLine("Updated balance = " + savingsAccount.BALANCE);

                    var transaction = new Savings_Transaction
                    {
                        ST_TRANSACTION_ID = Guid.NewGuid().ToString("N").Substring(0, 11),
                        ST_TRANSACTION_DATE = DateTime.Now,
                        ST_ACCOUNT_ID = savingsAccount.ID,
                        ST_DEPOSIT = amount,
                        ST_AMOUNT = amount
                    };

                    _context.Savings_Transaction.Add(transaction);


                    _context.SaveChanges();

                    System.Diagnostics.Debug.WriteLine("Deposit successful and saved!");
                    return true;
                }
                catch (System.Data.Entity.Validation.DbEntityValidationException ex)
                {
                    foreach (var eve in ex.EntityValidationErrors)
                    {
                        System.Diagnostics.Debug.WriteLine("Entity of type \"" + eve.Entry.Entity.GetType().Name + "\" in state \"" + eve.Entry.State + "\" has the following validation errors:");
                        foreach (var ve in eve.ValidationErrors)
                        {
                            System.Diagnostics.Debug.WriteLine("- Property: \"" + ve.PropertyName + "\", Error: \"" + ve.ErrorMessage + "\"");
                        }
                    }
                    return false;
                }

            }


            public bool Withdraw(string customerId, decimal amount)
            {
                System.Diagnostics.Debug.WriteLine("===== Withdraw Service Called =====");
                System.Diagnostics.Debug.WriteLine("customerId (string): " + customerId);
                System.Diagnostics.Debug.WriteLine("amount: " + amount);

                try
                {
                    if (string.IsNullOrWhiteSpace(customerId) || amount <= 0)
                    {
                        System.Diagnostics.Debug.WriteLine("Invalid inputs (null id or amount <= 0)");
                        return false;
                    }


                    var customer = _context.Customers.FirstOrDefault(c => c.C_ID == customerId);
                    if (customer == null)
                    {
                        System.Diagnostics.Debug.WriteLine("Customer not found for C_ID = " + customerId);
                        return false;
                    }


                    var savingsAccount = _context.Savings_Account
                                                 .Include("Savings_Transaction")
                                                 .FirstOrDefault(sa => sa.C_ID == customer.ID);

                    if (savingsAccount == null)
                    {
                        System.Diagnostics.Debug.WriteLine("Savings account not found for Customer.ID = " + customer.ID);
                        return false;
                    }

                    System.Diagnostics.Debug.WriteLine("Found Savings Account ID = " + savingsAccount.ID);
                    decimal currentBalance = savingsAccount.BALANCE.GetValueOrDefault();
                    System.Diagnostics.Debug.WriteLine("Current balance = " + currentBalance);


                    if (currentBalance < amount)
                    {
                        System.Diagnostics.Debug.WriteLine("Insufficient funds: balance=" + currentBalance + ", requested=" + amount);
                        return false;
                    }

                    savingsAccount.BALANCE = currentBalance - amount;
                    System.Diagnostics.Debug.WriteLine("Updated balance = " + savingsAccount.BALANCE);

                    var transaction = new Savings_Transaction
                    {
                        ST_TRANSACTION_ID = Guid.NewGuid().ToString("N").Substring(0, 11),
                        ST_TRANSACTION_DATE = DateTime.Now,
                        ST_ACCOUNT_ID = savingsAccount.ID,
                        ST_WITHDRAWL = amount,
                        ST_AMOUNT = amount
                    };

                    _context.Savings_Transaction.Add(transaction);


                    _context.SaveChanges();

                    System.Diagnostics.Debug.WriteLine("Withdraw successful and saved!");
                    return true;
                }
                catch (System.Data.Entity.Validation.DbEntityValidationException ex)
                {
                    foreach (var eve in ex.EntityValidationErrors)
                    {
                        System.Diagnostics.Debug.WriteLine("Entity of type \"" + eve.Entry.Entity.GetType().Name + "\" in state \"" + eve.Entry.State + "\" has the following validation errors:");
                        foreach (var ve in eve.ValidationErrors)
                        {
                            System.Diagnostics.Debug.WriteLine("- Property: \"" + ve.PropertyName + "\", Error: \"" + ve.ErrorMessage + "\"");
                        }
                    }
                    return false;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Withdraw error: " + ex.ToString());
                    return false;
                }
            }


        public Savings_Account GetAccountDetails(string customerId)
        {
            if (string.IsNullOrEmpty(customerId))
                return null;

            var customer = _context.Customers.FirstOrDefault(c => c.C_ID == customerId);
            if (customer == null)
                return null;

            var savingsAccount = _context.Savings_Account
                                         .Include("Savings_Transaction")
                                         .FirstOrDefault(sa =>
                                             sa.C_ID.ToString() == customerId ||
                                             sa.C_ID == customer.ID);

            return savingsAccount;
        }



        public List<Savings_Transaction> GetSavingsTransactions(string customerId)
            {
                var customer = _context.Customers.FirstOrDefault(c => c.C_ID == customerId);
                if (customer == null) return new List<Savings_Transaction>();

                var savingsAccount = _context.Savings_Account.FirstOrDefault(sa => sa.C_ID == customer.ID);
                if (savingsAccount == null) return new List<Savings_Transaction>();

                return _context.Savings_Transaction
                               .Where(t => t.ST_ACCOUNT_ID == savingsAccount.ID)
                               .OrderByDescending(t => t.ST_TRANSACTION_DATE)
                               .ToList();
            }

            public List<Fixed_Deposit_Transaction> GetFDTransactions(string customerId)
            {
                var customer = _context.Customers.FirstOrDefault(c => c.C_ID == customerId);
                if (customer == null) return new List<Fixed_Deposit_Transaction>();

                var fdAccounts = _context.Fixed_Deposit_Account
                                         .Where(fd => fd.C_ID == customer.ID)
                                         .Select(fd => fd.ID)
                                         .ToList();

                return _context.Fixed_Deposit_Transaction
                               .Where(ft => fdAccounts.Contains(ft.FT_ACCOUNT_ID))
                               .OrderByDescending(ft => ft.FT_TRANSACTION_DATE)
                               .ToList();
            }


            public List<Loan_Transaction> GetLoanTransactions(string customerId)
            {
                var customer = _context.Customers.FirstOrDefault(c => c.C_ID == customerId);
                if (customer == null) return new List<Loan_Transaction>();

                var loanAccounts = _context.Home_Loan_Account
                                           .Where(ln => ln.C_ID == customer.ID)
                                           .Select(ln => ln.ID)
                                           .ToList();

                return _context.Loan_Transaction
                               .Where(lt => loanAccounts.Contains(lt.LT_ACCOUNT_ID))
                               .OrderByDescending(lt => lt.LT_TRANSACTION_DATE)
                               .ToList();
            }


            public List<Fixed_Deposit_Account> GetFDAccounts(string customerId)
            {
                var customer = _context.Customers.FirstOrDefault(c => c.C_ID == customerId);
                if (customer == null) return new List<Fixed_Deposit_Account>();
                return _context.Fixed_Deposit_Account.Where(fd => fd.C_ID == customer.ID).ToList();
            }


            public bool WithdrawFD(int fdAccountId, bool premature)
            {
                try
                {
                    var fd = _context.Fixed_Deposit_Account.FirstOrDefault(f => f.ID == fdAccountId);
                    if (fd == null) return false;

                    decimal payoutAmount;
                    decimal principal = fd.AMOUNT.GetValueOrDefault();
                    decimal roi = fd.FD_ROI.GetValueOrDefault();

                    if (premature)
                    {

                        decimal effectiveRoi = Math.Max(0, roi - 1m);
                        payoutAmount = principal * (1 + (effectiveRoi / 100m));
                        fd.STATUS = "Closed (Premature)";
                    }
                    else
                    {
                        payoutAmount = principal * (1 + (roi / 100m));
                        fd.STATUS = "Closed";
                    }

                    var ft = new Fixed_Deposit_Transaction
                    {
                        FT_TRANSACTION_ID = Guid.NewGuid().ToString("N").Substring(0, 11),
                        FT_TRANSACTION_DATE = DateTime.Now,
                        FT_ACCOUNT_ID = fd.ID,
                        FT_AMOUNT = principal,
                        FT_PRECLOSURE = premature ? payoutAmount : (decimal?)null
                    };

                    _context.Fixed_Deposit_Transaction.Add(ft);
                    _context.SaveChanges();
                    return true;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("WithdrawFD error: " + ex);
                    return false;
                }
            }


            public List<Home_Loan_Account> GetLoanAccounts(string customerId)
            {
                var customer = _context.Customers.FirstOrDefault(c => c.C_ID == customerId);
                if (customer == null) return new List<Home_Loan_Account>();
                return _context.Home_Loan_Account.Where(l => l.C_ID == customer.ID).ToList();
            }

            public bool PayLoan(int loanId, decimal? amount, bool foreclose)
            {
                try
                {
                    var loan = _context.Home_Loan_Account.FirstOrDefault(l => l.ID == loanId);
                    if (loan == null) return false;
                    if (loan.STATUS == "Closed")
                    {
                        TempMessage = "This loan is already closed.";
                        return false;
                    }

                    decimal loanAmount = loan.LOAN_AMOUNT ?? 0;
                    decimal emi = loan.EMI ?? 0;
                    int tenure = loan.TENURE ?? 1;
                    decimal roi = loan.LN_ROI ?? 0;

                    int paidCount = _context.Loan_Transaction.Count(t => t.LT_ACCOUNT_ID == loanId && t.LT_EMI != null);
                    int remainingMonths = Math.Max(tenure - paidCount, 0);
                    decimal paidAmount = paidCount * emi;
                    decimal remainingBalance = loanAmount - paidAmount;

                    if (foreclose)
                    {
                        decimal interest = remainingBalance * (roi / 100m);
                        decimal penalty = remainingBalance * 0.02m;
                        decimal totalPayable = remainingBalance + interest + penalty;

                        loan.STATUS = "Closed";

                        var transaction = new Loan_Transaction
                        {
                            LT_TRANSACTION_ID = Guid.NewGuid().ToString("N").Substring(0, 11),
                            LT_TRANSACTION_DATE = DateTime.Now,
                            LT_ACCOUNT_ID = loan.ID,
                            LT_AMOUNT = totalPayable,
                            LT_PRECLOSE = totalPayable,
                            LT_TENURE = remainingMonths
                        };

                        _context.Loan_Transaction.Add(transaction);
                        _context.SaveChanges();

                        TempMessage = $"Loan foreclosed successfully. Paid ₹{totalPayable:F2} (including interest + penalty).";
                        return true;
                    }

                    if (remainingBalance <= 0)
                    {
                        TempMessage = "All EMIs already paid. Loan is complete.";
                        return false;
                    }

                    decimal payAmount = amount ?? emi;
                    DateTime nextEmiDate = DateTime.Now.AddMonths(1);

                    var emiTransaction = new Loan_Transaction
                    {
                        LT_TRANSACTION_ID = Guid.NewGuid().ToString("N").Substring(0, 11),
                        LT_TRANSACTION_DATE = DateTime.Now,
                        LT_ACCOUNT_ID = loan.ID,
                        LT_AMOUNT = payAmount,
                        LT_EMI = payAmount,
                        LT_EMI_DATE = nextEmiDate,
                        LT_TENURE = remainingMonths - 1
                    };

                    _context.Loan_Transaction.Add(emiTransaction);
                    _context.SaveChanges();

                    decimal newRemaining = remainingBalance - payAmount;
                    if (newRemaining < 0) newRemaining = 0;

                    TempMessage = $"EMI of ₹{payAmount:F2} paid successfully. ₹{newRemaining:F2} remaining. Next EMI due: {nextEmiDate:dd-MM-yyyy}.";
                    return true;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("PayLoan error: " + ex);
                    return false;
                }
            }


        }
    }




