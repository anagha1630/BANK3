using BankModel;
using BankModel.ViewModel;
using BankService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;

namespace BANK.Controllers
{
    public class ManagerController : Controller
    {

        private readonly bankdbEntities _context;

        private readonly AuthService _authService;

        private readonly ManagerService dbb;
        public ManagerController()
        {
            _context = new bankdbEntities();
            dbb = new ManagerService(_context);
        }



        [HttpGet]
        public ActionResult AddEmployee()
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Manager")
            {

                return new EmptyResult();
            }

            return View();
        }

        [HttpPost]
        public ActionResult AddEmployee(Employee employee)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Manager")
            {

                return new EmptyResult();
            }
              
                if (!Regex.IsMatch(employee.Employee_Name ?? "", @"^[A-Za-z\s]+$"))
            {
                ViewBag.Message = "Name should contain only letters and spaces.";
                return View(employee);
            }

            if (!Regex.IsMatch(employee.E_PAN ?? "", @"^[A-Za-z]{4}\d{4}$"))
            {
                ViewBag.Message = "PAN must be 4 letters followed by 4 digits.";
                return View(employee);
            }

            bool panExists = _context.Employees.Any(e => e.E_PAN == employee.E_PAN);
            if (panExists)
            {
                ViewBag.Message = "An employee with this PAN already exists.";
                return View(employee);
            }

            if (!Regex.IsMatch(employee.E_Mobile ?? "", @"^\d{10}$"))
            {
                ViewBag.Message = "Mobile number must be exactly 10 digits.";
                return View(employee);
            }

            if (employee.E_DOB >= DateTime.Today)
            {
                ViewBag.Message = "Date of Birth cannot be today or a future date.";
                return View(employee);
            }

           
            if (ModelState.IsValid)
            {
                _context.Employees.Add(employee);
                _context.SaveChanges();

                ViewBag.SuccessMessage = $"Employee created successfully! Employee ID: {employee.ID}";
                ModelState.Clear();
                return View(new Employee());
            }

            ViewBag.Message = "There was an error adding the employee.";
            return View(employee);
        }
        [HttpGet]
        public ActionResult RemoveEmployee()
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Manager")
            {

                return new EmptyResult();
            }
            return View();
        }

        [HttpPost]
        public ActionResult RemoveEmployee(string employeeId)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Manager")
            {

                return new EmptyResult();
            }
            if (string.IsNullOrWhiteSpace(employeeId))
            {
                ViewBag.Message = "Please provide a valid employee ID.";
                return View();
            }

            var employee = _context.Employees.FirstOrDefault(e => e.E_ID == employeeId);

            if (employee == null)
            {
                ViewBag.Message = "Employee not found.";
                return View();
            }

            _context.Employees.Remove(employee);
            _context.SaveChanges();

            ViewBag.SuccessMessage = $"Employee with ID {employeeId} removed successfully.";
            return View(); // Stay on the same page
        }

        public ActionResult ViewEmployees()
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Manager")
            {

                return new EmptyResult();
            }
            var employees = _context.Employees.ToList();
            return View(employees);
        }


        [HttpGet]
        public ActionResult OpenAccount()
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Manager")
            {

                return new EmptyResult();
            }
            return View();
        }

        [HttpPost]
        public ActionResult OpenAccount(string pan)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Manager")
            {

                return new EmptyResult();
            }
            if (string.IsNullOrWhiteSpace(pan))
            {
                ViewBag.Message = "Please enter a PAN number.";
                return View();
            }
            var panPattern = @"^[A-Z]{4}[0-9]{4}$";
            if (!System.Text.RegularExpressions.Regex.IsMatch(pan, panPattern))
            {
                ViewBag.Message = "Invalid PAN format. Please enter 4 alphabets followed by 4 digits (e.g., ABCD1234).";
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


        [HttpGet]
        public ActionResult CreateSavingsAccount()
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Manager")
            {

                return new EmptyResult();
            }
            if (Session["CustomerID"] == null)
            {
                TempData["ErrorMessage"] = "No customer selected. Please check PAN first.";
                return RedirectToAction("OpenAccount");
            }

            int customerId = (int)Session["CustomerID"];
            ViewBag.Customer = _context.Customers.Find(customerId);

            return View();
        }

        [HttpPost]
        public ActionResult CreateSavingsAccount(decimal initialBalance)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Manager")
            {

                return new EmptyResult();
            }
            if (Session["CustomerID"] == null)
            {
                TempData["ErrorMessage"] = "No customer selected. Please check PAN first.";
                return RedirectToAction("OpenAccount");
            }

            int customerId = (int)Session["CustomerID"];

            if (initialBalance < 1000)
            {
                TempData["ErrorMessage"] = "Initial balance must be at least 1000.";
                return RedirectToAction("CreateSavingsAccount");
            }

            var savingsAccount = new Savings_Account
            {
                C_ID = customerId,
                BALANCE = initialBalance,

            };

            _context.Savings_Account.Add(savingsAccount);
            _context.SaveChanges();

            TempData["SuccessMessage"] = $"Savings account created successfully with Account ID: {savingsAccount.SA_ACCOUNT_ID}";



            return RedirectToAction("Index");
        }



        [HttpGet]
        public ActionResult OpenFDAccount()
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Manager")
            {

                return new EmptyResult();
            }
            return View();
        }
        [HttpPost]
        public ActionResult OpenFDAccount(string pan)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Manager")
            {

                return new EmptyResult();
            }
            if (string.IsNullOrWhiteSpace(pan))
            {
                ViewBag.Message = "Please enter a valid PAN number.";
                return View();
            }
            var panPattern = @"^[A-Z]{4}[0-9]{4}$";
            if (!System.Text.RegularExpressions.Regex.IsMatch(pan, panPattern))
            {
                ViewBag.Message = "Invalid PAN format. Please enter 4 alphabets followed by 4 digits (e.g., ABCD1234).";
                return View();
            }


            var customer = _context.Customers
                .FirstOrDefault(c => c.C_PAN == pan);

            if (customer == null)
            {
                ViewBag.Message = "Customer not found.";
                return View();
            }

            ViewBag.Customer = customer;
            return View();
        }
        [Route("Manager/OpenLoanAccount")]
        public ActionResult OpenLoanAccount()
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Manager")
            {

                return new EmptyResult();
            }
            return View();
        }


        [HttpPost]
        [Route("Manager/OpenLoanAccount")]
        public ActionResult OpenLoanAccount(string pan)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Manager")
            {

                return new EmptyResult();
            }
            if (string.IsNullOrWhiteSpace(pan))
            {
                ViewBag.Message = "Please enter a PAN number.";
                return View();
            }
            var panPattern = @"^[A-Z]{4}[0-9]{4}$";
            if (!System.Text.RegularExpressions.Regex.IsMatch(pan, panPattern))
            {
                ViewBag.Message = "Invalid PAN format. Please enter 4 alphabets followed by 4 digits (e.g., ABCD1234).";
                return View();
            }


            var customer = _context.Customers.FirstOrDefault(c => c.C_PAN == pan);

            if (customer != null)
            {

                ViewBag.Customer = customer;
                Session["CustomerID"] = customer.ID;


                return View();
            }
            else
            {
                ViewBag.Message = "Customer not found. Please register.";
                return View();
            }
        }
        [HttpGet]
        public ActionResult CreateLoanAccount()
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Manager")
            {

                return new EmptyResult();
            }
            return View();
        }

        [HttpPost]
        [Route("Manager/CreateLoanAccount")]
        public ActionResult CreateLoanAccount(int customerId, decimal loanAmount, DateTime startDate, int tenure, string status)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Manager")
            {

                return new EmptyResult();
            }

            if (loanAmount < 10000)
            {
                TempData["ErrorMessage"] = "Loan amount must be at least ₹10,000.";
                return View();
            }


            if (startDate.Date < DateTime.Today)
            {
                TempData["ErrorMessage"] = "Start date cannot be in the past. It must be today or a future date.";
                return View();
            }


            var customer = _context.Customers.FirstOrDefault(c => c.ID == customerId);
            if (customer == null)
            {
                TempData["ErrorMessage"] = "Customer not found.";
                return View();
            }


            if (customer.C_SALARY <= 0)
            {
                TempData["ErrorMessage"] = "Customer salary cannot be zero or negative.";
                return View();
            }


            if (tenure <= 0)
            {
                TempData["ErrorMessage"] = "Tenure must be positive.";
                return View();
            }


            var dob = customer.C_DOB;
            var age = DateTime.Today.Year - dob.Year;
            if (dob.Date > DateTime.Today.AddYears(-age)) age--;

            decimal roi = loanAmount <= 500000 ? 10 : loanAmount <= 1000000 ? 9.5m : 9;

            if (age >= 60)
            {
                if (loanAmount > 100000)
                {
                    TempData["ErrorMessage"] = "Senior citizens cannot take a loan of more than ₹1 lakh.";
                    return View();
                }
                roi = 9.5m;
            }

            // EMI = Loan / Tenure
            decimal emi = loanAmount / tenure;


            if (emi > (customer.C_SALARY * 0.60m))
            {
                TempData["ErrorMessage"] = "EMI cannot exceed 60% of the monthly salary.";
                return View();
            }

            var ticks = DateTime.Now.Ticks.ToString();
            var shortTicks = ticks.Substring(ticks.Length - 5);
            var loanAccountNumber = $"LA{shortTicks}";

            var loanAccount = new Home_Loan_Account
            {
                C_ID = customerId,
                LOAN_AMOUNT = loanAmount,
                START_DATE = startDate,
                TENURE = tenure,
                LN_ROI = roi,
                EMI = emi,
                STATUS = status,
                LN_ACCOUNT_ID = loanAccountNumber
            };

            try
            {
                _context.Home_Loan_Account.Add(loanAccount);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Loan account created successfully.";
                ViewBag.LoanAccount = loanAccount;
                ViewBag.LoanAmount = loanAmount;
                ViewBag.Roi = roi;
                ViewBag.Emi = emi;

                return View("CreateLoanAccount");
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                var errorMessages = new List<string>();
                foreach (var validationErrors in ex.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        errorMessages.Add($"Property: {validationError.PropertyName} - Error: {validationError.ErrorMessage}");
                    }
                }

                TempData["ErrorMessage"] = "Validation failed: " + string.Join("; ", errorMessages);
                return View("CreateLoanAccount");
            }
        }


        [HttpGet]
        public ActionResult CustomerDetailsForLoan(string pan)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Manager")
            {

                return new EmptyResult();
            }
            var customer = _context.Customers.FirstOrDefault(c => c.C_PAN == pan);

            if (customer != null)
            {
                ViewBag.Customer = customer;
                Session["CustomerID"] = customer.ID;


                return View(customer);
            }
            else
            {
                TempData["PanNumber"] = pan;
                return RedirectToAction("Register", "Home");
            }
        }



        public Fixed_Deposit_Account AddFDAccount(int customerId, DateTime startDate, DateTime endDate, decimal amount, decimal fdRoi)
        {
            
            var fdAccount = new Fixed_Deposit_Account
            {
                C_ID = customerId,
                START_DATE = startDate,
                END_DATE = endDate,
                AMOUNT = amount,
                FD_ROI = fdRoi,
                //STATUS = status
            };

            _context.Fixed_Deposit_Account.Add(fdAccount);
            _context.SaveChanges();

            return fdAccount;
        }

        [HttpGet]
        public ActionResult CreateFDAccount(int customerId)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Manager")
            {

                return new EmptyResult();
            }
            var customer = _context.Customers.Find(customerId);
            if (customer == null)
            {
                TempData["ErrorMessage"] = "Customer not found.";
                return RedirectToAction("ManagerHome");
            }

            ViewBag.Customer = customer;
            return View(new FDAccountViewModel { CustomerId = customerId });
        }

        [HttpPost]
        public ActionResult CreateFDAccount(FDAccountViewModel model)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Manager")
            {

                return new EmptyResult();
            }
            if (ModelState.IsValid)
            {

                if (model.StartDate.Date != DateTime.Today)
                {
                    TempData["ErrorMessage"] = "Start date must be today's date.";
                    return View(model);
                }

                if (model.EndDate.Date <= DateTime.Today)
                {
                    TempData["ErrorMessage"] = "End date must be a future date.";
                    return View(model);
                }

                if (model.Amount < 10000)
                {
                    TempData["ErrorMessage"] = "FD amount must be at least ₹10,000.";
                    return View(model);
                }

                var customer = _context.Customers.Find(model.CustomerId);
                if (customer == null)
                {
                    TempData["ErrorMessage"] = "Customer not found.";
                    return RedirectToAction("ManagerHome");
                }


                decimal fdRoi = 0;
                DateTime startDate = model.StartDate;
                DateTime endDate = model.EndDate;
                var durationInYears = (endDate - startDate).Days / 365.0;

                if (durationInYears <= 1)
                    fdRoi = 6;
                else if (durationInYears > 1 && durationInYears <= 2)
                    fdRoi = 7;
                else
                    fdRoi = 8;

                var dob = customer.C_DOB;
                var age = DateTime.Today.Year - dob.Year;
                if (dob.Date > DateTime.Today.AddYears(-age))
                    age--;

                if (age >= 60)
                {
                    fdRoi += 0.5m;
                }






                model.FdRoi = fdRoi;
                decimal maturityAmount = model.Amount * (1 + (fdRoi / 100));


                var fdAccount = new Fixed_Deposit_Account
                {
                    C_ID = model.CustomerId,
                    START_DATE = model.StartDate,
                    END_DATE = model.EndDate,
                    FD_ROI = fdRoi,
                    AMOUNT = model.Amount,
                    STATUS = "Active"
                };

                _context.Fixed_Deposit_Account.Add(fdAccount);
                _context.SaveChanges();

                ViewBag.FDAccountId = fdAccount.ID;
                ViewBag.FdRoi = fdRoi;
                ViewBag.MaturityAmount = maturityAmount;
                TempData["SuccessMessage"] = "FD Account created successfully.";

                return View(model);
            }

            TempData["ErrorMessage"] = "Invalid input.";
            return View(model);
        }

        public ActionResult CloseAccount()
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Manager")
            {

                return new EmptyResult();
            }
            return View();
        }

        [HttpPost]
        public ActionResult CloseAccount(string pan)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Manager")
            {

                return new EmptyResult();
            }
            var message = dbb.CloseAccount(pan);
            ViewBag.Message = message;

            var customer = _context.Customers.FirstOrDefault(c => c.C_PAN == pan);
            ViewBag.Customer = customer;

            return View();
        }


       
public ActionResult ViewTransactions()
    {
            if (Session["Role"] == null || Session["Role"].ToString() != "Manager")
            {

                return new EmptyResult();
            }
            var model = new ManagerViewTransactionsViewModel
        {
            SavingsTransactions = _context.Savings_Transaction
                .OrderByDescending(t => t.ST_TRANSACTION_DATE)
                .ToList(),

            FDTransactions = _context.Fixed_Deposit_Transaction
                .OrderByDescending(t => t.FT_TRANSACTION_DATE)
                .ToList(),

            LoanTransactions = _context.Loan_Transaction
                .OrderByDescending(t => t.LT_TRANSACTION_DATE)
                .ToList()
        };

        return View(model);
    }



}
}




