using Microsoft.AspNetCore.Mvc;
using WebAppEmpMVC.HttpClients;
using WebAppEmpMVC.Models.Dto;
using WebAppEmpMVC.Models.ViewModels;

namespace WebAppEmpMVC.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly IGenericHttpClient _httpClient;

        public EmployeesController(IGenericHttpClient httpClient)
        {
            _httpClient = httpClient;
        }


        public IActionResult Index()
        {
            return View();
        }

        public async Task<ActionResult> EmployeeDetails(int id)
        {
            var employee = await _httpClient.GetAsAsync<EmployeeDto>($"{ApiConstants.GetEmployeeDetails}/{id}");

            if (employee == null)
                return NotFound();

            var viewModel = new EmployeeViewModel
            {
                EmployeeId=employee.EmployeeId,
                FullName=employee.FullName,
                Department = employee.Department,
                Designation = employee.Designation,
                Salary = employee.Salary,
                JoinDate = employee.JoinDate,
                Username = employee.Username,
                Role = employee.Role,
                Addresses=employee.Addresses.Select(a=>new AddressViewModel
                {
                    Id=a.Id,
                    HouseNo=a.HouseNo,
                    HouseName=a.HouseName,
                    Place=a.Place,
                    City=a.City,
                    State=a.State,
                }).ToList()
            };

            return View(viewModel);
        }

        public async Task<IActionResult> DetailsPartial(int userid)
        {
            var data = await _httpClient.GetAsAsync<EmployeeViewModel>(
                ApiConstants.GetEmployeeDetails + "/" + userid
            );

            if (data == null)
                return NotFound();

            return PartialView("_EmployeeDetailsPartial", data);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(UserEntryViewModel model)
        {
            var response = await _httpClient.PostAsAsync<UserResponseViewModel>(
                ApiConstants.RegisterUser, model
            );

            return Json(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee(EmployeeEntryViewModel model)
        {
            var response = await _httpClient.PostAsAsync<EmployeeResponseViewModel>(
                ApiConstants.CreateEmployee, model
            );

            return Json(response);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            string url = $"{ApiConstants.DeleteEmployee}/{id}";

            bool isSuccess = await _httpClient.DeleteAsAsync(url);

            if (isSuccess)
                return Json(true);

            return BadRequest("Delete failed");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] EmployeeViewModel model)
        {

            var payload = new
            {
                EmployeeId = model.EmployeeId,
                FullName = model.FullName,
                Department = model.Department,
                Designation = model.Designation,
                Salary = model.Salary,
                JoinDate = model.JoinDate,
                UserId= model.UserId
            };

            bool isUpdated = await _httpClient.PutAsAsync<bool>(
                $"{ApiConstants.UpdateEmployee}/{model.EmployeeId}",
                payload,
                false 
            );

            if (isUpdated)
                return Json(new { success = true });
            else
                return NotFound(new { success = false, message = "Employee not found or update failed." });
        }

    }
}
