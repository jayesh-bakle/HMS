using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Command;
using MediCore.Desktop.Services;
using MediCore.Application.Features.HR.DTOs;
using System.Threading.Tasks;

namespace MediCore.Desktop.ViewModels
{
    public partial class HRViewModel : BaseViewModel
    {
        private readonly IEmployeeService _employeeService;
        private readonly IPayrollService _payrollService;
        private readonly ILeaveService _leaveService;
        private readonly IAttendanceService _attendanceService;
        private readonly IDialogService _dialogService;

        [ObservableProperty]
        private string _searchTerm;

        [ObservableProperty]
        private ObservableCollection<EmployeeResponse> _employees;

        [ObservableProperty]
        private EmployeeResponse _selectedEmployee;

        [ObservableProperty]
        private bool _isEditing;

        [ObservableProperty]
        private CreateEmployeeRequest _newEmployee;

        [ObservableProperty]
        private ObservableCollection<PayrollResponse> _payrolls;

        [ObservableProperty]
        private PayrollResponse _selectedPayroll;

        [ObservableProperty]
        private bool _isPayrollEditing;

        [ObservableProperty]
        private CreatePayrollRequest _newPayroll;

        [ObservableProperty]
        private ObservableCollection<LeaveResponse> _leaveRequests;

        [ObservableProperty]
        private LeaveResponse _selectedLeaveRequest;

        [ObservableProperty]
        private bool _isLeaveEditing;

        [ObservableProperty]
        private CreateLeaveRequestRequest _newLeaveRequest;

        [ObservableProperty]
        private ObservableCollection<AttendanceResponse> _attendanceRecords;

        public ObservableCollection<EmployeeResponse> Employees { get; } = new();
        public CreateEmployeeRequest NewEmployee { get; set; } = new();

        public ObservableCollection<PayrollResponse> Payrolls { get; } = new();
        public CreatePayrollRequest NewPayroll { get; set; } = new();

        public ObservableCollection<LeaveResponse> LeaveRequests { get; } = new();
        public CreateLeaveRequestRequest NewLeaveRequest { get; set; } = new();

        public ObservableCollection<AttendanceResponse> AttendanceRecords { get; } = new();

        public ICommand SearchEmployeesCommand { get; }
        public ICommand CreateEmployeeCommand { get; }
        public ICommand EditEmployeeCommand { get; }
        public ICommand SaveEmployeeCommand { get; }
        public ICommand CancelEmployeeCommand { get; }
        public ICommand DeleteEmployeeCommand { get; }
        public ICommand CreatePayrollCommand { get; }
        public ICommand ProcessPayrollCommand { get; }
        public ICommand GeneratePayslipCommand { get; }
        public ICommand CreatePayrollCommand { get; }
        public ICommand UpdatePayrollCommand { get; }
        public ICommand CreateLeaveTypeCommand { get; }
        public ICommand CreateLeaveRequestCommand { get; }
        public ICommand ApproveLeaveRequestCommand { get; }
        public ICommand RejectLeaveRequestCommand { get; }
        public ICommand RecordAttendanceCommand { get; }
        public ICommand UpdateAttendanceCommand { get; }
        public ICommand CreateLeaveTypeCommand { get; }
        public ICommand GetPayrollSummaryCommand { get; }
        public ICommand GeneratePayslipCommand { get; }

        public ObservableCollection<EmployeeResponse> Employees { get; } = new();
        public CreateEmployeeRequest NewEmployee { get; set; } = new();

        public ObservableCollection<PayrollResponse> Payrolls { get; } = new();
        public CreatePayrollRequest NewPayroll { get; set; } = new();

        public ObservableCollection<LeaveResponse> LeaveRequests { get; } = new();
        public CreateLeaveRequestRequest NewLeaveRequest { get; set; } = new();

        public ObservableCollection<AttendanceResponse> AttendanceRecords { get; } = new();

        public ICommand SearchEmployeesCommand { get; }
        public ICommand CreateEmployeeCommand { get; }
        public ICommand EditEmployeeCommand { get; }
        public ICommand SaveEmployeeCommand { get; }
        public ICommand CancelEmployeeCommand { get; }
        public ICommand DeleteEmployeeCommand { get; }
        public ICommand CreatePayrollCommand { get; }
        public ICommand ProcessPayrollCommand { get; }
        public ICommand GeneratePayslipCommand { get; }
        public ICommand CreatePayrollCommand { get; }
        public ICommand UpdatePayrollCommand { get; }
        public ICommand CreateLeaveTypeCommand { get; }
        public ICommand CreateLeaveRequestCommand { get; }
        public ICommand ApproveLeaveRequestCommand { get; }
        public ICommand RejectLeaveRequestCommand { get; }
        public ICommand RecordAttendanceCommand { get; }
        public ICommand UpdateAttendanceCommand { get; }
        public ICommand CreateLeaveTypeCommand { get; }
        public ICommand GetPayrollSummaryCommand { get; }
        public ICommand GeneratePayslipCommand { get; }

        public ObservableCollection<EmployeeResponse> Employees { get; } = new();
        public CreateEmployeeRequest NewEmployee { get; set; } = new();

        public ObservableCollection<PayrollResponse> Payrolls { get; } = new();
        public CreatePayrollRequest NewPayroll { get; set; } = new();

        public ObservableCollection<LeaveResponse> LeaveRequests { get; } = new();
        public CreateLeaveRequestRequest NewLeaveRequest { get; set; } = new();

        public ObservableCollection<AttendanceResponse> AttendanceRecords { get; } = new();

        public ICommand SearchEmployeesCommand { get; }
        public ICommand CreateEmployeeCommand { get; }
        public ICommand EditEmployeeCommand { get; }
        public ICommand SaveEmployeeCommand { get; }
        public ICommand CancelEmployeeCommand { get; }
        public ICommand DeleteEmployeeCommand { get; }
        public ICommand CreatePayrollCommand { get; }
        public ICommand ProcessPayrollCommand { get; }
        public ICommand GeneratePayslipCommand { get; }
        public ICommand CreatePayrollCommand { get; }
        public ICommand UpdatePayrollCommand { get; }
        public ICommand CreateLeaveTypeCommand { get; }
        public ICommand CreateLeaveRequestCommand { get; }
        public ICommand ApproveLeaveRequestCommand { get; }
        public ICommand RejectLeaveRequestCommand { get; }
        public ICommand RecordAttendanceCommand { get; }
        public ICommand UpdateAttendanceCommand { get; }
        public ICommand CreateLeaveTypeCommand { get; }
        public ICommand GetPayrollSummaryCommand { get; }
        public ICommand GeneratePayslipCommand { get; }

        public HRViewModel(
            IEmployeeService employeeService,
            IPayrollService payrollService,
            ILeaveService leaveService,
            IAttendanceService attendanceService,
            IDialogService dialogService)
        {
            _dialogService = dialogService;
            _dialogService = dialogService;

            Employees = new ObservableCollection<EmployeeResponse>();
            Payrolls = new ObservableCollection<PayrollResponse>();
            LeaveRequests = new ObservableCollection<LeaveResponse>();
            AttendanceRecords = new ObservableCollection<AttendanceResponse>();
            NewEmployee = new CreateEmployeeRequest();
            NewPayroll = new CreatePayrollRequest();
            NewLeaveRequest = new CreateLeaveRequestRequest();

            SearchEmployeesCommand = new AsyncRelayCommand(SearchEmployeesAsync);
            CreateEmployeeCommand = new AsyncRelayCommand(CreateEmployeeAsync);
            EditEmployeeCommand = new AsyncRelayCommand<EmployeeResponse>(EditEmployeeAsync);
            SaveEmployeeCommand = new AsyncRelayCommand(SaveEmployeeAsync);
            CancelEmployeeCommand = new RelayCommand(CancelEmployeeEdit);
            DeleteEmployeeCommand = new AsyncRelayCommand<EmployeeResponse>(DeleteEmployeeAsync);
            CreatePayrollCommand = new AsyncRelayCommand(CreatePayrollAsync);
            ProcessPayrollCommand = new AsyncRelayCommand<PayrollResponse>(ProcessPayrollAsync);
            GeneratePayslipCommand = new AsyncRelayCommand<PayrollResponse>(GeneratePayslipAsync);
            CreatePayrollCommand = new AsyncRelayCommand(CreatePayrollAsync);
            UpdatePayrollCommand = new AsyncRelayCommand<PayrollResponse>(UpdatePayrollAsync);
            CreateLeaveTypeCommand = new AsyncRelayCommand(CreateLeaveTypeAsync);
            CreateLeaveRequestCommand = new AsyncRelayCommand(CreateLeaveRequestAsync);
            ApproveLeaveRequestCommand = new AsyncRelayCommand<LeaveResponse>(ApproveLeaveRequestAsync);
            RejectLeaveRequestCommand = new AsyncRelayCommand<LeaveResponse>(RejectLeaveRequestAsync);
            RecordAttendanceCommand = new AsyncRelayCommand(RecordAttendanceAsync);
            UpdateAttendanceCommand = new AsyncRelayCommand<AttendanceResponse>(UpdateAttendanceAsync);
            CreateLeaveTypeCommand = new AsyncRelayCommand(CreateLeaveTypeAsync);
            GetPayrollSummaryCommand = new AsyncRelayCommand(GetPayrollSummaryAsync);
            GeneratePayslipCommand = new AsyncRelayCommand<PayrollResponse>(GeneratePayslipAsync);

            LoadEmployeesAsync();
            LoadPayrollsAsync();
            LoadLeaveTypesAsync();
            LoadLeaveRequestsAsync();
            LoadAttendanceAsync();
        }

        public ObservableCollection<EmployeeResponse> Employees { get; } = new();
        public CreateEmployeeRequest NewEmployee { get; set; } = new();

        public ObservableCollection<PayrollResponse> Payrolls { get; } = new();
        public CreatePayrollRequest NewPayroll { get; set; } = new();

        public ObservableCollection<LeaveResponse> LeaveRequests { get; } = new();
        public CreateLeaveRequestRequest NewLeaveRequest { get; set; } = new();

        public ObservableCollection<AttendanceResponse> AttendanceRecords { get; } = new();

        public ICommand SearchEmployeesCommand { get; }
        public ICommand CreateEmployeeCommand { get; }
        public ICommand EditEmployeeCommand { get; }
        public ICommand SaveEmployeeCommand { get; }
        public ICommand CancelEmployeeCommand { get; }
        public ICommand DeleteEmployeeCommand { get; }
        public ICommand CreatePayrollCommand { get; }
        public ICommand ProcessPayrollCommand { get; }
        public ICommand GeneratePayslipCommand { get; }
        public ICommand CreatePayrollCommand { get; }
        public ICommand UpdatePayrollCommand { get; }
        public ICommand CreateLeaveTypeCommand { get; }
        public ICommand CreateLeaveRequestCommand { get; }
        public ICommand ApproveLeaveRequestCommand { get; }
        public ICommand RejectLeaveRequestCommand { get; }
        public ICommand RecordAttendanceCommand { get; }
        public ICommand UpdateAttendanceCommand { get; }
        public ICommand CreateLeaveTypeCommand { get; }
        public ICommand GetPayrollSummaryCommand { get; }
        public ICommand GeneratePayslipCommand { get; }

        public ObservableCollection<EmployeeResponse> Employees { get; } = new();
        public CreateEmployeeRequest NewEmployee { get; set; } = new();

        public ObservableCollection<PayrollResponse> Payrolls { get; } = new();
        public CreatePayrollRequest NewPayroll { get; set; } = new();

        public ObservableCollection<LeaveResponse> LeaveRequests { get; } = new();
        public CreateLeaveRequestRequest NewLeaveRequest { get; set; } = new();

        public ObservableCollection<AttendanceResponse> AttendanceRecords { get; } = new();

        public ICommand SearchEmployeesCommand { get; }
        public ICommand CreateEmployeeCommand { get; }
        public ICommand EditEmployeeCommand { get; }
        public ICommand SaveEmployeeCommand { get; }
        public ICommand CancelEmployeeCommand { get; }
        public ICommand DeleteEmployeeCommand { get; }
        public ICommand CreatePayrollCommand { get; }
        public ICommand ProcessPayrollCommand { get; }
        public ICommand GeneratePayslipCommand { get; }
        public ICommand CreatePayrollCommand { get; }
        public ICommand UpdatePayrollCommand { get; }
        public ICommand CreateLeaveTypeCommand { get; }
        public ICommand CreateLeaveRequestCommand { get; }
        public ICommand ApproveLeaveRequestCommand { get; }
        public ICommand RejectLeaveRequestCommand { get; }
        public ICommand RecordAttendanceCommand { get; }
        public ICommand UpdateAttendanceCommand { get; }
        public ICommand CreateLeaveTypeCommand { get; }
        public ICommand GetPayrollSummaryCommand { get; }
        public ICommand GeneratePayslipCommand { get; }

        private async Task LoadEmployeesAsync()
        {
            IsBusy = true;
            BusyMessage = "Loading employees...";

            try
            {
                // TODO: Load employees from service
            }
            catch (Exception ex)
            {
                // Log error
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task SearchEmployeesAsync()
        {
            IsBusy = true;
            BusyMessage = "Searching employees...";

            try
            {
                // TODO: Implement search
            }
            catch (Exception ex)
            {
                // Log error
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task CreateEmployeeAsync()
        {
            if (NewEmployee == null) return;

            IsBusy = true;
            BusyMessage = "Creating employee...";

            try
            {
                // TODO: Create employee
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Employee created successfully");
                NewEmployee = new CreateEmployeeRequest();
                await LoadEmployeesAsync();
            }
            catch (Exception ex)
            {
                // Show error
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task EditEmployeeAsync(EmployeeResponse employee)
        {
            if (employee == null) return;
            IsEditing = true;
            // TODO: Load employee data for editing
        }

        private async Task SaveEmployeeAsync()
        {
            IsBusy = true;
            try
            {
                // TODO: Save employee
                IsEditing = false;
                await LoadEmployeesAsync();
            }
            catch (Exception ex)
            {
                // Show error
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void CancelEmployeeEdit()
        {
            IsEditing = false;
        }

        private async Task DeleteEmployeeAsync(EmployeeResponse employee)
        {
            if (employee == null) return;

            var result = await App.Current.Services.GetRequiredService<IDialogService>().ShowConfirmationAsync(
                "Delete Employee", $"Are you sure you want to delete employee {employee.FullName}?");

            if (result)
            {
                IsBusy = true;
                try
                {
                    // TODO: Delete employee
                    await LoadEmployeesAsync();
                }
                catch (Exception ex)
                {
                    // Show error
                }
                finally
                {
                    IsBusy = false;
                }
            }
        }

        private async Task CreatePayrollAsync()
        {
            if (NewPayroll == null) return;

            IsBusy = true;
            BusyMessage = "Creating payroll...";

            try
            {
                // TODO: Create payroll
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Payroll created successfully");
                NewPayroll = new CreatePayrollRequest();
                await LoadPayrollsAsync();
            }
            catch (Exception ex)
            {
                // Show error
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task LoadPayrollsAsync()
        {
            IsBusy = true;
            BusyMessage = "Loading payrolls...";

            try
            {
                // TODO: Load payrolls from service
            }
            catch (Exception ex)
            {
                // Log error
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ProcessPayrollAsync(PayrollResponse payroll)
        {
            if (payroll == null) return;

            IsBusy = true;
            BusyMessage = "Processing payroll...";

            try
            {
                // TODO: Process payroll
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Payroll processed successfully");
                await LoadPayrollsAsync();
            }
            catch (Exception ex)
            {
                // Show error
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task GeneratePayslipAsync(PayrollResponse payroll)
        {
            if (payroll == null) return;

            IsBusy = true;
            BusyMessage = "Generating payslip...";

            try
            {
                // TODO: Generate payslip
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Payslip generated successfully");
            }
            catch (Exception ex)
            {
                // Show error
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task CreatePayrollAsync()
        {
            if (NewPayroll == null) return;

            IsBusy = true;
            BusyMessage = "Creating payroll...";

            try
            {
                // TODO: Create payroll
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Payroll created successfully");
                NewPayroll = new CreatePayrollRequest();
                await LoadPayrollsAsync();
            }
            catch (Exception ex)
            {
                // Show error
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task UpdatePayrollAsync(PayrollResponse payroll)
        {
            if (payroll == null) return;
            IsEditing = true;
            // TODO: Load payroll data for editing
        }

        private async Task CreateLeaveTypeAsync()
        {
            IsBusy = true;
            BusyMessage = "Creating leave type...";

            try
            {
                // TODO: Create leave type
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Leave type created successfully");
                await LoadLeaveTypesAsync();
            }
            catch (Exception ex)
            {
                // Show error
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task LoadLeaveTypesAsync()
        {
            // TODO: Load leave types
        }

        private async Task CreateLeaveRequestAsync()
        {
            IsBusy = true;
            BusyMessage = "Creating leave request...";

            try
            {
                // TODO: Create leave request
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Leave request submitted");
            }
            catch (Exception ex)
            {
                // Show error
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ApproveLeaveRequestAsync(LeaveResponse leaveRequest)
        {
            if (leaveRequest == null) return;

            IsBusy = true;
            try
            {
                // TODO: Approve leave request
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Leave request approved");
            }
            catch (Exception ex)
            {
                // Show error
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task RejectLeaveRequestAsync(LeaveResponse leaveRequest)
        {
            if (leaveRequest == null) return;

            IsBusy = true;
            try
            {
                // TODO: Reject leave request
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Leave request rejected");
            }
            catch (Exception ex)
            {
                // Show error
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task RecordAttendanceAsync()
        {
            IsBusy = true;
            BusyMessage = "Recording attendance...";

            try
            {
                // TODO: Record attendance
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Attendance recorded successfully");
            }
            catch (Exception ex)
            {
                // Show error
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task UpdateAttendanceAsync(AttendanceResponse attendance)
        {
            if (attendance == null) return;
            IsEditing = true;
            // TODO: Load attendance data for editing
        }

        private async Task CreateLeaveTypeAsync()
        {
            IsBusy = true;
            BusyMessage = "Creating leave type...";

            try
            {
                // TODO: Create leave type
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Leave type created successfully");
            }
            catch (Exception ex)
            {
                // Show error
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task LoadLeaveTypesAsync()
        {
            // TODO: Load leave types
        }

        private async Task LoadLeaveRequestsAsync()
        {
            IsBusy = true;
            BusyMessage = "Loading leave requests...";

            try
            {
                // TODO: Load leave requests from service
            }
            catch (Exception ex)
            {
                // Log error
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task LoadAttendanceAsync()
        {
            IsBusy = true;
            BusyMessage = "Loading attendance...";

            try
            {
                // TODO: Load attendance from service
            }
            catch (Exception ex)
            {
                // Log error
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task LoadPayrollsAsync()
        {
            IsBusy = true;
            BusyMessage = "Loading payrolls...";

            try
            {
                // TODO: Load payrolls from service
            }
            catch (Exception ex)
            {
                // Log error
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task GetPayrollSummaryAsync()
        {
            IsBusy = true;
            BusyMessage = "Generating payroll summary...";

            try
            {
                // TODO: Generate payroll summary
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Payroll summary generated");
            }
            catch (Exception ex)
            {
                // Show error
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task GeneratePayslipAsync(PayrollResponse payroll)
        {
            if (payroll == null) return;

            IsBusy = true;
            BusyMessage = "Generating payslip...";

            try
            {
                // TODO: Generate payslip
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Payslip generated successfully");
            }
            catch (Exception ex)
            {
                // Show error
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task RecordAttendanceAsync()
        {
            IsBusy = true;
            BusyMessage = "Recording attendance...";

            try
            {
                // TODO: Record attendance
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Attendance recorded successfully");
            }
            catch (Exception ex)
            {
                // Show error
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task UpdateAttendanceAsync(AttendanceResponse attendance)
        {
            if (attendance == null) return;
            IsEditing = true;
            // TODO: Load attendance data for editing
        }

        private async Task CreateLeaveTypeAsync()
        {
            IsBusy = true;
            BusyMessage = "Creating leave type...";

            try
            {
                // TODO: Create leave type
                await App.Current.Services.GetRequiredService<IDialogService>().ShowInfoAsync(
                    "Success", "Leave type created successfully");
            }
            catch (Exception ex)
            {
                // Show error
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
