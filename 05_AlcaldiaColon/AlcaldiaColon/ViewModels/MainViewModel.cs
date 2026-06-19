using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AlcaldiaColon.Models;
using AlcaldiaColon.Services;

namespace AlcaldiaColon.ViewModels;

public partial class IncidentTypeViewModel : ObservableObject
{
    public IncidentTypeInfo Info { get; }

    [ObservableProperty]
    private bool _isSelected;

    public IncidentTypeViewModel(IncidentTypeInfo info)
    {
        Info = info;
    }
}

public partial class MainViewModel : ObservableObject
{
    private readonly IncidentService _service;

    // ── Paso actual (0 = formulario, 1 = confirmación)
    [ObservableProperty] private int _currentStep = 0;

    // ── Tipos de incidente
    public ObservableCollection<IncidentTypeViewModel> IncidentTypes { get; } = new();

    [ObservableProperty] private IncidentTypeViewModel? _selectedType;

    // ── Ubicación
    [ObservableProperty] private string _location = string.Empty;
    [ObservableProperty] private bool _isGpsLoading;
    [ObservableProperty] private string _gpsStatus = string.Empty;

    // ── Severidad (1-5)
    [ObservableProperty] private double _severity = 3;
    [ObservableProperty] private string _severityLabel = "Moderado";

    // ── Fotos
    public ObservableCollection<string> PhotoPaths { get; } = new();
    [ObservableProperty] private bool _canAddMorePhotos = true;

    // ── Datos de contacto
    [ObservableProperty] private string _reporterName = string.Empty;
    [ObservableProperty] private string _reporterPhone = string.Empty;
    [ObservableProperty] private bool _wantsSms = true;

    // ── Validación
    [ObservableProperty] private string _validationError = string.Empty;

    // ── Confirmación
    [ObservableProperty] private string _ticketNumber = string.Empty;
    [ObservableProperty] private bool _isSending;

    public MainViewModel(IncidentService service)
    {
        _service = service;
        foreach (var info in IncidentTypeInfo.All)
            IncidentTypes.Add(new IncidentTypeViewModel(info));
    }

    partial void OnSeverityChanged(double value)
    {
        SeverityLabel = value switch
        {
            <= 1 => "Leve",
            <= 2 => "Moderado bajo",
            <= 3 => "Moderado",
            <= 4 => "Moderado alto",
            _    => "Urgente"
        };
    }

    [RelayCommand]
    private void SelectType(IncidentTypeViewModel vm)
    {
        if (SelectedType != null)
            SelectedType.IsSelected = false;

        vm.IsSelected = true;
        SelectedType = vm;
        ValidationError = string.Empty;
    }

    [RelayCommand]
    private async Task UseGpsAsync()
    {
        IsGpsLoading = true;
        GpsStatus = "Obteniendo ubicación…";

        // Simulación de GPS (en producción usar sensores reales / plataforma específica)
        await Task.Delay(1500);

        IsGpsLoading = false;
        GpsStatus = "✓ Ubicación obtenida";
        Location = "13.7942° N, 89.5597° O  (Colón, La Libertad)";
    }

    [RelayCommand]
    private void AddPhoto(string path)
    {
        if (PhotoPaths.Count >= 3) return;
        PhotoPaths.Add(path);
        CanAddMorePhotos = PhotoPaths.Count < 3;
    }

    [RelayCommand]
    private void RemovePhoto(string path)
    {
        PhotoPaths.Remove(path);
        CanAddMorePhotos = PhotoPaths.Count < 3;
    }

    [RelayCommand]
    private async Task SubmitAsync()
    {
        // Validar campos requeridos
        if (SelectedType == null)
        {
            ValidationError = "Por favor selecciona el tipo de incidente.";
            return;
        }
        if (string.IsNullOrWhiteSpace(Location))
        {
            ValidationError = "Por favor indica la ubicación del problema.";
            return;
        }
        if (string.IsNullOrWhiteSpace(ReporterName))
        {
            ValidationError = "Por favor ingresa tu nombre.";
            return;
        }
        if (string.IsNullOrWhiteSpace(ReporterPhone))
        {
            ValidationError = "Por favor ingresa tu teléfono de contacto.";
            return;
        }

        ValidationError = string.Empty;
        IsSending = true;

        var incident = new Incident
        {
            Type        = SelectedType.Info.Type,
            Location    = Location,
            Severity    = (SeverityLevel)Math.Round(Severity),
            PhotoPaths  = new List<string>(PhotoPaths),
            ReporterName  = ReporterName.Trim(),
            ReporterPhone = ReporterPhone.Trim(),
            WantsSmsUpdates = WantsSms,
        };

        await Task.Delay(800); // simular envío de red
        TicketNumber = await _service.SubmitAsync(incident);

        IsSending = false;
        CurrentStep = 1;
    }

    [RelayCommand]
    private void Cancel()
    {
        // Resetear formulario
        if (SelectedType != null) { SelectedType.IsSelected = false; SelectedType = null; }
        Location = string.Empty;
        GpsStatus = string.Empty;
        Severity = 3;
        PhotoPaths.Clear();
        CanAddMorePhotos = true;
        ReporterName = string.Empty;
        ReporterPhone = string.Empty;
        WantsSms = true;
        ValidationError = string.Empty;
        CurrentStep = 0;
    }

    [RelayCommand]
    private async Task OpenPhotoPickerAsync()
    {
        if (PhotoPaths.Count >= 3) return;

        // Acceder a la ventana principal a través de la aplicación Avalonia
        var topLevel = Avalonia.Application.Current?.ApplicationLifetime is
            Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop
            ? desktop.MainWindow
            : null;

        if (topLevel == null) return;

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Seleccionar foto del incidente",
            AllowMultiple = true,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("Imágenes") { Patterns = new[] { "*.jpg", "*.jpeg", "*.png" } }
            }
        });

        foreach (var file in files)
        {
            if (PhotoPaths.Count >= 3) break;
            PhotoPaths.Add(file.Path.LocalPath);
        }
        CanAddMorePhotos = PhotoPaths.Count < 3;
    }

    [RelayCommand]
    private void NewReport() => Cancel();
}
