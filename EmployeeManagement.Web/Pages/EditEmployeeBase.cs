using AutoMapper;
using EmployeeManagement.Models;
using EmployeeManagement.Web.Services;
using EmployeeManagement.Web.ViewModels;
using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeManagement.Web.Pages
{
    public class EditEmployeeBase : ComponentBase
    {
        [Inject]
        public IEmployeeService EmployeeService { get; set; }

        public Employee Employee { get; set; } = new Employee();

        public EditEmployeeModel EditEmployeeModel { get; set; } = new EditEmployeeModel();

        [Inject]
        public IDepartmentService DepartmentService { get; set; }

        public List<Department> Departments { get; set; } = new List<Department>();

        public string DepartmentId { get; set; }

        [Parameter]
        public string Id { get; set; }

        [Inject]
        public NavigationManager NavigationManager { get; set; }

        // ⭐ Injection AutoMapper
        [Inject]
        public IMapper Mapper { get; set; }

        protected async override Task OnInitializedAsync()
        {
            // Charger l’employé depuis l’API
            Employee = await EmployeeService.GetEmployee(int.Parse(Id));

            // Charger les départements
            Departments = (await DepartmentService.GetDepartments()).ToList();

            // Préparer DepartmentId pour le <select>
            DepartmentId = Employee.DepartmentId.ToString();

            // --- MAPPING AutoMapper ---
            Mapper.Map(Employee, EditEmployeeModel);
        }

        protected async Task HandleValidSubmit()
        {
            // Mettre à jour l’ID du département sélectionné
            EditEmployeeModel.DepartmentId = int.Parse(DepartmentId);

            // --- MAPPING inverse AutoMapper (Form → Employee) ---
            Mapper.Map(EditEmployeeModel, Employee);

            // Envoyer la mise à jour à l’API
            var result = await EmployeeService.UpdateEmployee(Employee);

            if (result != null)
            {
                NavigationManager.NavigateTo("/EmployeeList");
            }
        }

        public IEmployeeService GetEmployeeService()
        {
            return EmployeeService;
        }

        protected async Task Delete_Click()
        {
            await EmployeeService.DeleteEmployee(Employee.EmployeeId);

           
                // Redirection vers la liste après suppression
                NavigationManager.NavigateTo("/EmployeeList");
            
        }

    }
}
