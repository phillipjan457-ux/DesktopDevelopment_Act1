using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EquipmentBorrowing.Application.Interfaces;
using EquipmentBorrowing.Domain;
using System.Linq;

namespace EquipmentBorrowing.Desktop.ViewModels;

public partial class EquipmentViewModel : ViewModelBase
{
    private readonly IEquipmentBorrowingOperations _operations;

    [ObservableProperty]
    private ObservableCollection<Equipment> equipmentList = new();

    [ObservableProperty]
    private ObservableCollection<Student> studentList = new();

    [ObservableProperty]
    private Equipment? selectedEquipment;

    [ObservableProperty]
    private Student? selectedStudent;

    [ObservableProperty]
    private string? statusMessage;
    [ObservableProperty]
    private string studentIdInput = string.Empty;

    [ObservableProperty]
    private string studentNameInput = string.Empty;

    [ObservableProperty]
    private string studentContactInput = string.Empty;
    [ObservableProperty]
    private string equipmentIdInput = string.Empty;

    [ObservableProperty]
    private string equipmentNameInput = string.Empty;

    [ObservableProperty]
    private string equipmentDescriptionInput = string.Empty;

    [ObservableProperty]
    private string equipmentUpdateNameInput = string.Empty;

    [ObservableProperty]
    private string equipmentUpdateDescriptionInput = string.Empty;

    [ObservableProperty]
    private Student? selectedStudentForUpdate;

    [ObservableProperty]
    private string studentUpdateNameInput = string.Empty;


    [ObservableProperty]
    private string studentUpdateContactInput = string.Empty;

    [ObservableProperty]
    private bool studentUpdateIsAuthorizedInput = true;
    [ObservableProperty]
    private ObservableCollection<EquipmentCheckoutOption> checkoutEquipmentOptions = new();

    [ObservableProperty]
    private Student? selectedCheckoutStudent;

    [ObservableProperty]
    private DateTimeOffset? expectedReturnDateInput =
        DateTimeOffset.Now.Date.AddDays(14);
    [ObservableProperty]
    private string multiCheckoutStatusMessage = string.Empty;

    [ObservableProperty]
    private string borrowStatusMessage = string.Empty;
    [ObservableProperty]
    private string studentUpdateIdInput = string.Empty;
    [ObservableProperty]
    private string equipmentUpdateIdInput = string.Empty;

    [ObservableProperty]
    private string equipmentUpdateStatusMessage = string.Empty;

    partial void OnSelectedEquipmentChanged(Equipment? value)
    {
        EquipmentUpdateNameInput = value?.Name ?? string.Empty;
        EquipmentUpdateDescriptionInput = value?.Description ?? string.Empty;
        EquipmentUpdateIdInput = value?.EquipmentId ?? string.Empty;
    }

    partial void OnSelectedStudentForUpdateChanged(Student? value)
    {
        StudentUpdateNameInput = value?.Name ?? string.Empty;

        StudentUpdateContactInput = value?.Contact ?? string.Empty;
        StudentUpdateIsAuthorizedInput = value?.IsAuthorized ?? true;
        StudentUpdateIdInput = value?.StudentId ?? string.Empty;
    }

    public EquipmentViewModel(IEquipmentBorrowingOperations operations)
    {
        _operations = operations;
        RefreshCommand.Execute(null);
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        StatusMessage = "Loading from the API...";
        await LoadDataAsync();
        if (StatusMessage == "Loading from the API...")
            StatusMessage = "Up to date.";
    }

    private async Task LoadDataAsync()
    {
        try
        {
            var equipment = await _operations.GetEquipmentAsync();
            var students = await _operations.GetStudentsAsync();

            EquipmentList = new ObservableCollection<Equipment>(equipment);
            CheckoutEquipmentOptions =
    new ObservableCollection<EquipmentCheckoutOption>(
        equipment.Select(item => new EquipmentCheckoutOption(item)));
            StudentList = new ObservableCollection<Student>(students);
        }
        catch (Exception ex)
        {
            StatusMessage = ex is EquipmentBorrowing.Desktop.Services.ApiFailure ? ex.Message : "Could not load equipment and students. Please reopen this section to retry.";
        }
    }
    [RelayCommand]
    private async Task UpdateStudentAsync()
    {
        if (SelectedStudentForUpdate is null)
        {
            StatusMessage = "Select a student first.";
            return;
        }

        if (string.IsNullOrWhiteSpace(StudentUpdateNameInput))
        {
            StatusMessage = "Student name is required.";
            return;
        }

        try
        {
            var result = await _operations.UpdateStudentAsync(
    SelectedStudentForUpdate.PublicId.ToString(),
    StudentUpdateIdInput,
    StudentUpdateNameInput,
    null,
    StudentUpdateContactInput,
    StudentUpdateIsAuthorizedInput);


            StatusMessage = result.Message;

            if (result.IsSuccess)
            {
                SelectedStudentForUpdate = null;
                await LoadDataAsync();
            }
        }
        catch (Exception ex)
        {
            StatusMessage = ex is EquipmentBorrowing.Desktop.Services.ApiFailure ? ex.Message : "Could not update the student. Please try again.";
        }
    }
    [RelayCommand]
    private async Task RegisterStudentAsync()
    {
        if (string.IsNullOrWhiteSpace(StudentIdInput) ||
            string.IsNullOrWhiteSpace(StudentNameInput))
        {
            StatusMessage = "Student ID and name are required.";
            return;
        }

        try
        {
            var result = await _operations.RegisterStudentAsync(
                StudentIdInput,
                StudentNameInput,
                StudentContactInput);

            StatusMessage = result.Message;

            if (result.IsSuccess)
            {
                StudentIdInput = string.Empty;
                StudentNameInput = string.Empty;
                StudentContactInput = string.Empty;
                await LoadDataAsync();
            }
        }
        catch (Exception ex)
        {
            StatusMessage = ex is EquipmentBorrowing.Desktop.Services.ApiFailure ? ex.Message : "Could not register the student. Check the ID and try again.";
        }
    }

    [RelayCommand]
    private async Task BorrowAsync()
    {
        if (SelectedStudent is null)
        {
            StatusMessage = "Please select a student.";
            return;
        }

        if (SelectedEquipment is null)
        {
            StatusMessage = "Please select equipment to borrow.";
            return;
        }

        try
        {
            var result = await _operations.BorrowAsync(
                SelectedStudent.PublicId.ToString(),
                SelectedEquipment.PublicId.ToString());

            StatusMessage = result.Message;

            if (result.IsSuccess)
            {
                await LoadDataAsync();
            }
        }
        catch (Exception ex)
        {
            StatusMessage = ex is EquipmentBorrowing.Desktop.Services.ApiFailure ? ex.Message : "Could not complete the borrowing. Reload the equipment list before retrying.";
        }
    }

    [RelayCommand]
    private async Task RegisterEquipmentAsync()
    {
        if (string.IsNullOrWhiteSpace(EquipmentIdInput) ||
            string.IsNullOrWhiteSpace(EquipmentNameInput))
        {
            StatusMessage = "Equipment ID and name are required.";
            return;
        }

        try
        {
            var result = await _operations.RegisterEquipmentAsync(
                EquipmentIdInput,
                EquipmentNameInput,
                EquipmentDescriptionInput);

            StatusMessage = result.Message;

            if (result.IsSuccess)
            {
                EquipmentIdInput = string.Empty;
                EquipmentNameInput = string.Empty;
                EquipmentDescriptionInput = string.Empty;
                await LoadDataAsync();
            }
        }
        catch (Exception ex)
        {
            StatusMessage = ex is EquipmentBorrowing.Desktop.Services.ApiFailure ? ex.Message : "Could not register the equipment. Check the ID and try again.";
        }
    }
    [RelayCommand]
    private async Task UpdateEquipmentAsync()
    {
        if (SelectedEquipment is null)
        {
            EquipmentUpdateStatusMessage = "Select equipment from the list first.";
            return;
        }

        if (string.IsNullOrWhiteSpace(EquipmentUpdateIdInput) ||
            string.IsNullOrWhiteSpace(EquipmentUpdateNameInput))
        {
            EquipmentUpdateStatusMessage = "Equipment ID and name are required.";
            return;
        }

        try
        {
            var result = await _operations.UpdateEquipmentAsync(
                SelectedEquipment.PublicId.ToString(),
                EquipmentUpdateIdInput,
                EquipmentUpdateNameInput,
                EquipmentUpdateDescriptionInput);

            EquipmentUpdateStatusMessage = result.Message;

            if (result.IsSuccess)
            {
                SelectedEquipment = null;
                await LoadDataAsync();
            }
        }
        catch (Exception ex)
        {
            EquipmentUpdateStatusMessage = ex is EquipmentBorrowing.Desktop.Services.ApiFailure ? ex.Message : "Could not update the equipment. Please try again.";
        }
    }
    [RelayCommand]
    private async Task CheckoutMultipleAsync()
    {
        if (SelectedCheckoutStudent is null)
        {
            MultiCheckoutStatusMessage = "Select a student.";
            return;
        }

        var selectedIds = CheckoutEquipmentOptions
            .Where(option => option.IsSelected)
            .Select(option => option.Equipment.PublicId.ToString())
            .ToArray();

        if (selectedIds.Length < 2)
        {
            MultiCheckoutStatusMessage = "Select at least two equipment items.";
            return;
        }

        if (ExpectedReturnDateInput is null)
        {
            MultiCheckoutStatusMessage = "Choose an expected return date.";
            return;
        }

        try
        {
            var result = await _operations.CheckoutMultipleAsync(
                SelectedCheckoutStudent.PublicId.ToString(),
                selectedIds,
                DateOnly.FromDateTime(ExpectedReturnDateInput.Value.DateTime));

            MultiCheckoutStatusMessage = result.Message;

            if (result.IsSuccess)
            {
                SelectedCheckoutStudent = null;
                await LoadDataAsync();
            }
        }
        catch (Exception ex)
        {
            MultiCheckoutStatusMessage = ex is EquipmentBorrowing.Desktop.Services.ApiFailure ? ex.Message : "Checkout could not be confirmed. Refresh the lists and check Active Borrowings before retrying.";
            await LoadDataAsync();
        }
    }
}