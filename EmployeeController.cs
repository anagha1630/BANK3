using BankModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using BankModel.ViewModel;
using BankService;

namespace BANK.Controllers
{
   
        public class EmployeeController : Controller
        {
            private readonly bankdbEntities _context;
            private readonly EmployeeService _service;

            public EmployeeController()
            {
                _context = new bankdbEntities();
                _service = new EmployeeService(_context);
            }

            // ---------------- HOME ----------------
            public ActionResult EmployeeHome()
            {
                if (Session["Role"] == null || Session["Role"].ToString() != "Employee")
                    return new EmptyResult();

                return View();
            }

            // ---------------- OPEN SAVINGS ACCOUNT ----------------
            [HttpGet]
            public ActionResult OpenAccount()
            {
                if (Session["Role"] == null || Session["Role"].ToString() != "Employee")
                    return new EmptyResult();
                return View();
            }

            [HttpPost]
            public ActionResult OpenAccount(string pan)
            {
                if (Session["Role"] == null || Session["Role"].ToString() != "Employee")
                    return new EmptyResult();

                if (string.IsNullOrWhiteSpace(pan))
                {
                    ViewBag.Message = "Please enter a PAN number.";
                    return View();
                }

                if (!Regex.IsMatch(pan, @"^[A-Z]{4}[0-9]{4}$"))
                {
                    ViewBag.Message = "Invalid PAN format.";
                    return View();
                }

                var customer = _context.Customers.FirstOrDefault(c => c.C_PAN == pan);
                if (customer != null)
                {
                    ViewBag.Customer = customer;
                    Session["CustomerID"] = customer.ID;
                    return View("CustomerDetails", customer);
                }
                else
                {
                    TempData["PanNumber"] = pan;
                    return RedirectToAction("Register", "Home");
                }
            }

            // ---------------- CREATE SAVINGS ACCOUNT ----------------
            [HttpGet]
            public ActionResult CreateSavingsAccount()
            {
                if (Session["Role"] == null || Session["Role"].ToString() != "Employee")
                    return new EmptyResult();

                if (Session["CustomerID"] == null)
                {
                    TempData["ErrorMessage"] = "No customer selected.";
                    return RedirectToAction("OpenAccount");
                }

                int customerId = (int)Session["CustomerID"];
                ViewBag.Customer = _context.Customers.Find(customerId);
                return View();
            }

            [HttpPost]
            public ActionResult CreateSavingsAccount(decimal initialBalance)
            {
                if (Session["Role"] == null || Session["Role"].ToString() != "Employee")
                    return new EmptyResult();

                if (Session["CustomerID"] == null)
                    return RedirectToAction("OpenAccount");

                int customerId = (int)Session["CustomerID"];
                if (initialBalance < 1000)
                {
                    TempData["ErrorMessage"] = "Initial balance must be at least 1000.";
                    return RedirectToAction("CreateSavingsAccount");
                }

                var savingsAccount = _service.AddSavingsAccount(customerId, initialBalance);
                TempData["SuccessMessage"] = $"Savings Account Created! Account ID: {savingsAccount.SA_ACCOUNT_ID}";
                return RedirectToAction("EmployeeHome");
            }

            // ---------------- FD ACCOUNT ----------------
            [HttpGet]
            public ActionResult OpenFDAccount()
            {
                if (Session["Role"] == null || Session["Role"].ToString() != "Employee")
                    return new EmptyResult();
                return View();
            }

            [HttpPost]
            public ActionResult OpenFDAccount(string pan)
            {
                if (Session["Role"] == null || Session["Role"].ToString() != "Employee")
                    return new EmptyResult();

                if (string.IsNullOrWhiteSpace(pan))
                {
                    ViewBag.Message = "Please enter a valid PAN.";
                    return View();
                }

                var customer = _context.Customers.FirstOrDefault(c => c.C_PAN == pan);
                if (customer == null)
                {
                    ViewBag.Message = "Customer not found.";
                    return View();
                }

                ViewBag.Customer = customer;
                return View();
            }

            [HttpGet]
            public ActionResult CreateFDAccount(int customerId)
            {
                if (Session["Role"] == null || Session["Role"].ToString() != "Employee")
                    return new EmptyResult();

                var customer = _context.Customers.Find(customerId);
                if (customer == null)
                {
                    TempData["ErrorMessage"] = "Customer not found.";
                    return RedirectToAction("EmployeeHome");
                }

                ViewBag.Customer = customer;
                return View(new FDAccountViewModel { CustomerId = customerId });
            }

            [HttpPost]
            public ActionResult CreateFDAccount(FDAccountViewModel model)
            {
                if (Session["Role"] == null || Session["Role"].ToString() != "Employee")
                    return new EmptyResult();

                if (ModelState.IsValid)
                {
                    var result = _service.AddFDAccount(model.CustomerId, model.StartDate, model.EndDate, model.Amount);
                    TempData["SuccessMessage"] = $"FD Account created successfully! Interest: {result.FD_ROI}%";
                    return View(model);
                }

                TempData["ErrorMessage"] = "Invalid input.";
                return View(model);
            }

            // ---------------- LOAN ACCOUNT ----------------
            [HttpGet]
            public ActionResult OpenLoanAccount()
            {
                if (Session["Role"] == null || Session["Role"].ToString() != "Employee")
                    return new EmptyResult();
                return View();
            }

            [HttpPost]
            public ActionResult OpenLoanAccount(string pan)
            {
                if (Session["Role"] == null || Session["Role"].ToString() != "Employee")
                    return new EmptyResult();

                if (string.IsNullOrWhiteSpace(pan))
                {
                    ViewBag.Message = "Enter a PAN number.";
                    return View();
                }

                var customer = _context.Customers.FirstOrDefault(c => c.C_PAN == pan);
                if (customer != null)
                {
                    ViewBag.Customer = customer;
                    Session["CustomerID"] = customer.ID;
                    return View();
                }

                ViewBag.Message = "Customer not found.";
                return View();
            }

            [HttpGet]
            public ActionResult CreateLoanAccount()
            {
                if (Session["Role"] == null || Session["Role"].ToString() != "Employee")
                    return new EmptyResult();
                return View();
            }

            [HttpPost]
            public ActionResult CreateLoanAccount(int customerId, decimal loanAmount, DateTime startDate, int tenure)
            {
                if (Session["Role"] == null || Session["Role"].ToString() != "Employee")
                    return new EmptyResult();

                var result = _service.CreateLoanAccount(customerId, loanAmount, startDate, tenure);
                TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;

                return View();
            }

            // ---------------- VIEW TRANSACTIONS ----------------
            public ActionResult ViewTransactions()
            {
                if (Session["Role"] == null || Session["Role"].ToString() != "Employee")
                    return new EmptyResult();

                var model = new ManagerViewTransactionsViewModel
                {
                    SavingsTransactions = _context.Savings_Transaction.OrderByDescending(t => t.ST_TRANSACTION_DATE).ToList(),
                    FDTransactions = _context.Fixed_Deposit_Transaction.OrderByDescending(t => t.FT_TRANSACTION_DATE).ToList(),
                    LoanTransactions = _context.Loan_Transaction.OrderByDescending(t => t.LT_TRANSACTION_DATE).ToList()
                };
                return View(model);
            }

            // ---------------- CLOSE ACCOUNT ----------------
            [HttpGet]
            public ActionResult CloseAccount()
            {
                if (Session["Role"] == null || Session["Role"].ToString() != "Employee")
                    return new EmptyResult();
                return View();
            }

            [HttpPost]
            public ActionResult CloseAccount(string pan)
            {
                if (Session["Role"] == null || Session["Role"].ToString() != "Employee")
                    return new EmptyResult();

                var message = _service.CloseAccount(pan);
                ViewBag.Message = message;

                var customer = _context.Customers.FirstOrDefault(c => c.C_PAN == pan);
                ViewBag.Customer = customer;

                return View();
            }
        }
    }
