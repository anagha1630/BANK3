using BankModel;
using BankService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BANK.Controllers

{
    public class CustomerController : Controller
    {

        private readonly CustomerService _customerService;

        public CustomerController()
        {
            _customerService = new CustomerService(new bankdbEntities());
        }


        public ActionResult DepositForm(string customerId)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Customer")
            {

                return new EmptyResult();
            }
            var savingsAccount = _customerService.GetAccountDetails(customerId);

            if (savingsAccount == null)
            {
                TempData["ErrorMessage"] = "Savings account not found.";
                return RedirectToAction("CustomerHome", "Home");
            }

            return View(savingsAccount);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Deposit(string customerId, decimal amount)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Customer")
            {

                return new EmptyResult();
            }
            if (string.IsNullOrWhiteSpace(customerId))
            {
                TempData["ErrorMessage"] = "Customer ID missing.";
                return RedirectToAction("CustomerHome", "Customer");
            }

            if (amount <= 0)
            {
                TempData["ErrorMessage"] = "Amount must be greater than zero.";
                return RedirectToAction("DepositForm", new { customerId });
            }

            var success = _customerService.Deposit(customerId, amount);

            if (success)
            {
                TempData["SuccessMessage"] = "Deposit successful!";
                return RedirectToAction("ViewAccountDetails", new { customerId });
            }

            TempData["ErrorMessage"] = "Deposit failed. Please try again.";
            return RedirectToAction("DepositForm", new { customerId });
        }


        public ActionResult WithdrawForm(string customerId)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Customer")
            {

                return new EmptyResult();
            }


            if (Session["Role"] == null || Session["Role"].ToString() != "Customer")
            {

                return new EmptyResult();
            }


            var savingsAccount = _customerService.GetAccountDetails(customerId);
            if (savingsAccount == null)
            {
                TempData["ErrorMessage"] = "Savings account not found.";
                return RedirectToAction("CustomerHome", "Customer");
            }

            return View(savingsAccount);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Withdraw(string customerId, decimal amount)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Customer")
            {

                return new EmptyResult();
            }
            if (string.IsNullOrWhiteSpace(customerId))
            {
                TempData["ErrorMessage"] = "Customer ID missing.";
                return RedirectToAction("CustomerHome", "Customer");
            }

            if (amount <= 0)
            {
                TempData["ErrorMessage"] = "Amount must be greater than zero.";
                return RedirectToAction("WithdrawForm", new { customerId });
            }

            var success = _customerService.Withdraw(customerId, amount);

            if (success)
            {
                TempData["SuccessMessage"] = "Withdrawal successful!";
                return RedirectToAction("ViewAccountDetails", new { customerId });
            }

            TempData["ErrorMessage"] = "Withdrawal failed. Please check your balance and try again.";
            return RedirectToAction("WithdrawForm", new { customerId });
        }


        public ActionResult ViewAccountDetails(string customerId)
        {
            if (string.IsNullOrEmpty(customerId) && Session["CustomerId"] != null)
                customerId = Session["CustomerId"].ToString();

            var account = _customerService.GetAccountDetails(customerId);
            return View(account);
        }


        public ActionResult CustomerHome()
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Customer")
            {

                return new EmptyResult();
            }
            return View();
        }



        public ActionResult ViewTransactions(string customerId)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Customer")
            {

                return new EmptyResult();
            }
            var savings = _customerService.GetSavingsTransactions(customerId);
            var fds = _customerService.GetFDTransactions(customerId);
            var loans = _customerService.GetLoanTransactions(customerId);

            var model = new BankModel.ViewModel.CustomerTransactionsViewModel
            {
                CustomerId = customerId,
                SavingsTransactions = savings,
                FDTransactions = fds,
                LoanTransactions = loans
            };

            return View(model);
        }


        [HttpGet]
        public ActionResult FDWithdrawForm(string customerId)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Customer")
            {

                return new EmptyResult();
            }
            var fds = _customerService.GetFDAccounts(customerId);
            ViewBag.CustomerId = customerId;
            return View(fds);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult FDWithdraw(int fdAccountId, bool premature)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Customer")
            {

                return new EmptyResult();
            }
            string customerId = Session["CustomerId"] as string;
            var success = _customerService.WithdrawFD(fdAccountId, premature);

            TempData[success ? "SuccessMessage" : "ErrorMessage"] = success
                ? (premature ? "Premature FD withdrawal successful." : "FD withdrawn successfully.")
                : "FD withdrawal failed.";

            return RedirectToAction("ViewTransactions", new { customerId });
        }


        [HttpGet]
        public ActionResult LoanPaymentForm(string customerId)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Customer")
            {

                return new EmptyResult();
            }
            var loans = _customerService.GetLoanAccounts(customerId);
            ViewBag.CustomerId = customerId;
            return View(loans);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LoanPayment(int loanId, decimal? amount, bool foreclose)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Customer")
            {

                return new EmptyResult();
            }
            string customerId = Session["CustomerId"] as string;

            var success = _customerService.PayLoan(loanId, amount, foreclose);

            TempData[success ? "SuccessMessage" : "ErrorMessage"] = success
                ? BankService.CustomerService.TempMessage
                : "Loan payment failed.";

            return RedirectToAction("LoanPaymentForm", new { customerId });
        }

    }
}
