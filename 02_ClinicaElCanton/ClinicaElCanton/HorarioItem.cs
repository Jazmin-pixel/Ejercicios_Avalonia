using CommunityToolkit.Mvvm.ComponentModel;

namespace ClinicaElCanton.Models;

public partial class HorarioItem : ObservableObject
{
    [ObservableProperty]
    private string hora = "";

    [ObservableProperty]
    private bool ocupado;

    [ObservableProperty]
    private bool seleccionado;

    public bool Disponible => !Ocupado;

    partial void OnOcupadoChanged(bool value)
    {
        OnPropertyChanged(nameof(Disponible));
    }
}