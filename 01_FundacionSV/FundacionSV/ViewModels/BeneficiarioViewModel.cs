using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using FundacionSV.Models;

namespace FundacionSV.ViewModels;

public class RelayCommand : ICommand
{
    private readonly Action<object?> _execute;
    private readonly Func<object?, bool>? _canExecute;

    public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;

    public void Execute(object? parameter) => _execute(parameter);

    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}

public class BeneficiarioViewModel : INotifyPropertyChanged
{
    private readonly Beneficiario _model = new();

    // ── Datos personales ──────────────────────────────────────────────
    private string _nombreCompleto = string.Empty;
    public string NombreCompleto
    {
        get => _nombreCompleto;
        set
        {
            _nombreCompleto = value;
            _model.NombreCompleto = value;
            OnPropertyChanged();
            ActualizarIniciales();
        }
    }

    private string _documento = string.Empty;
    public string Documento
    {
        get => _documento;
        set { _documento = value; _model.Documento = value; OnPropertyChanged(); }
    }

    private DateTimeOffset? _fechaNacimiento;
    public DateTimeOffset? FechaNacimiento
    {
        get => _fechaNacimiento;
        set
        {
            _fechaNacimiento = value;
            _model.FechaNacimiento = value?.DateTime;
            OnPropertyChanged();
            CalcularEdad();
        }
    }

    private string _generoSeleccionado = "Femenino";
    public string GeneroSeleccionado
    {
        get => _generoSeleccionado;
        set { _generoSeleccionado = value; _model.Genero = value; OnPropertyChanged(); }
    }

    private int _edad;
    public int Edad
    {
        get => _edad;
        set { _edad = value; OnPropertyChanged(); }
    }

    private string _ocupacion = string.Empty;
    public string Ocupacion
    {
        get => _ocupacion;
        set { _ocupacion = value; _model.OcupacionPrincipal = value; OnPropertyChanged(); }
    }

    private string _iniciales = "??";
    public string Iniciales
    {
        get => _iniciales;
        set { _iniciales = value; OnPropertyChanged(); }
    }

    // ── Dirección ─────────────────────────────────────────────────────
    private string _departamentoSeleccionado = "La Libertad";
    public string DepartamentoSeleccionado
    {
        get => _departamentoSeleccionado;
        set
        {
            _departamentoSeleccionado = value;
            _model.Departamento = value;
            OnPropertyChanged();
            ActualizarMunicipios();
        }
    }

    private string _municipioSeleccionado = string.Empty;
    public string MunicipioSeleccionado
    {
        get => _municipioSeleccionado;
        set { _municipioSeleccionado = value; _model.Municipio = value; OnPropertyChanged(); }
    }

    private string _direccionDetallada = string.Empty;
    public string DireccionDetallada
    {
        get => _direccionDetallada;
        set { _direccionDetallada = value; _model.DireccionDetallada = value; OnPropertyChanged(); }
    }

    // ── Vulnerabilidad ────────────────────────────────────────────────
    private bool _esMadreSoltera;
    public bool EsMadreSoltera
    {
        get => _esMadreSoltera;
        set { _esMadreSoltera = value; _model.EsMadreSolteraJefaHogar = value; OnPropertyChanged(); }
    }

    private bool _hogarPobreza;
    public bool HogarPobreza
    {
        get => _hogarPobreza;
        set { _hogarPobreza = value; _model.HogarBajoLineaPobreza = value; OnPropertyChanged(); }
    }

    private bool _victimaViolencia;
    public bool VictimaViolencia
    {
        get => _victimaViolencia;
        set { _victimaViolencia = value; _model.VictimaViolenciaIntrafamiliar = value; OnPropertyChanged(); }
    }

    private bool _personaDiscapacidad;
    public bool PersonaDiscapacidad
    {
        get => _personaDiscapacidad;
        set { _personaDiscapacidad = value; _model.PersonaConDiscapacidad = value; OnPropertyChanged(); }
    }

    private bool _adultoMayorSinPension;
    public bool AdultoMayorSinPension
    {
        get => _adultoMayorSinPension;
        set { _adultoMayorSinPension = value; _model.AdultoMayorSinPension = value; OnPropertyChanged(); }
    }

    private bool _personaRetornada;
    public bool PersonaRetornada
    {
        get => _personaRetornada;
        set { _personaRetornada = value; _model.PersonaRetornada = value; OnPropertyChanged(); }
    }

    private bool _autorizaDatos = true;
    public bool AutorizaDatos
    {
        get => _autorizaDatos;
        set { _autorizaDatos = value; _model.AutorizaDatos = value; OnPropertyChanged(); }
    }

    // ── Familiares ────────────────────────────────────────────────────
    private string _numPersonasHogar = "1";
    public string NumPersonasHogar
    {
        get => _numPersonasHogar;
        set { _numPersonasHogar = value; OnPropertyChanged(); }
    }

    private string _numHijos = "0";
    public string NumHijos
    {
        get => _numHijos;
        set { _numHijos = value; OnPropertyChanged(); }
    }

    private string _responsableEconomico = string.Empty;
    public string ResponsableEconomico
    {
        get => _responsableEconomico;
        set { _responsableEconomico = value; OnPropertyChanged(); }
    }

    // ── Necesidades ───────────────────────────────────────────────────
    private bool _necesitaAlimentacion;
    public bool NecesitaAlimentacion
    {
        get => _necesitaAlimentacion;
        set { _necesitaAlimentacion = value; _model.NecesitaAlimentacion = value; OnPropertyChanged(); }
    }

    private bool _necesitaEducacion;
    public bool NecesitaEducacion
    {
        get => _necesitaEducacion;
        set { _necesitaEducacion = value; _model.NecesitaEducacion = value; OnPropertyChanged(); }
    }

    private bool _necesitaSalud;
    public bool NecesitaSalud
    {
        get => _necesitaSalud;
        set { _necesitaSalud = value; _model.NecesitaSaludComunitaria = value; OnPropertyChanged(); }
    }

    private string _observaciones = string.Empty;
    public string Observaciones
    {
        get => _observaciones;
        set { _observaciones = value; OnPropertyChanged(); }
    }

    // ── Estado UI ─────────────────────────────────────────────────────
    private string _mensajeEstado = string.Empty;
    public string MensajeEstado
    {
        get => _mensajeEstado;
        set { _mensajeEstado = value; OnPropertyChanged(); }
    }

    private bool _mostrarMensaje;
    public bool MostrarMensaje
    {
        get => _mostrarMensaje;
        set { _mostrarMensaje = value; OnPropertyChanged(); }
    }

    // ── Colecciones ───────────────────────────────────────────────────
    public ObservableCollection<string> Generos { get; } = new()
    {
        "Femenino", "Masculino", "No binario", "Prefiero no decir"
    };

    public ObservableCollection<string> Departamentos { get; } = new()
    {
        "Ahuachapán","Cabañas","Chalatenango","Cuscatlán","La Libertad",
        "La Paz","La Unión","Morazán","San Miguel","San Salvador",
        "San Vicente","Santa Ana","Sonsonate","Usulután"
    };

    private ObservableCollection<string> _municipios = new();
    public ObservableCollection<string> Municipios
    {
        get => _municipios;
        set { _municipios = value; OnPropertyChanged(); }
    }

    // ── Comandos ──────────────────────────────────────────────────────
    public ICommand RegistrarCommand { get; }
    public ICommand GuardarBorradorCommand { get; }
    public ICommand CancelarCommand { get; }

    public BeneficiarioViewModel()
    {
        RegistrarCommand      = new RelayCommand(_ => Registrar());
        GuardarBorradorCommand = new RelayCommand(_ => GuardarBorrador());
        CancelarCommand       = new RelayCommand(_ => Cancelar());

        ActualizarMunicipios();
        MunicipioSeleccionado = "Colón";
    }

    // ── Lógica ────────────────────────────────────────────────────────
    private void CalcularEdad()
    {
        if (_fechaNacimiento is null) { Edad = 0; return; }
        var hoy = DateTime.Today;
        var nacimiento = _fechaNacimiento.Value.Date;
        int edad = hoy.Year - nacimiento.Year;
        if (nacimiento > hoy.AddYears(-edad)) edad--;
        Edad = edad;
    }

    private void ActualizarIniciales()
    {
        var partes = NombreCompleto.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (partes.Length >= 2)
            Iniciales = $"{partes[0][0]}{partes[1][0]}".ToUpper();
        else if (partes.Length == 1 && partes[0].Length > 0)
            Iniciales = partes[0][0].ToString().ToUpper();
        else
            Iniciales = "??";
    }

    private void ActualizarMunicipios()
    {
        var mapa = new System.Collections.Generic.Dictionary<string, string[]>
        {
            ["La Libertad"] = new[] { "Antiguo Cuscatlán","Ciudad Arce","Colon","Comasagua","Huizúcar","Jayaque","Jicalapa","La Libertad","Nuevo Cuscatlán","Nueva San Salvador","Opico","Quezaltepeque","Sacacoyo","San José Villanueva","San Juan Opico","San Matías","San Pablo Tacachico","Talnique","Tamanique","Teotepeque","Tepecoyo","Zaragoza" },
            ["San Salvador"] = new[] { "Aguilares","Apopa","Ayutuxtepeque","Cuscatancingo","Delgado","El Paisnal","Guazapa","Ilopango","Mejicanos","Nejapa","Panchimalco","Rosario de Mora","San Marcos","San Martín","San Salvador","Santiago Texacuangos","Santo Tomás","Soyapango","Tonacatepeque" },
            ["Santa Ana"] = new[] { "Candelaria de la Frontera","Chalchuapa","Coatepeque","El Congo","El Porvenir","Masahuat","Metapán","San Antonio Pajonal","San Sebastián Salitrillo","Santa Ana","Santa Rosa Guachipilín","Santiago de la Frontera","Texistepeque" },
            ["San Miguel"] = new[] { "Carolina","Chapeltique","Chinameca","Chirilagua","Ciudad Barrios","Comacarán","El Tránsito","Lolotique","Moncagua","Nueva Guadalupe","Nuevo Edén de San Juan","Quelepa","San Antonio","San Gerardo","San Jorge","San Luis de la Reina","San Miguel","San Rafael Oriente","Sesori","Uluazapa" },
            ["Usulután"] = new[] { "Alegría","Berlín","California","Concepción Batres","El Triunfo","Ereguayquín","Estanzuelas","Jiquilisco","Jucuapa","Jucuarán","Mercedes Umaña","Nueva Granada","Ozatlán","Puerto El Triunfo","San Agustín","San Buenaventura","San Dionisio","San Francisco Javier","Santa Elena","Santa María","Santiago de María","Tecapán","Usulután" },
        };

        Municipios.Clear();
        if (mapa.TryGetValue(DepartamentoSeleccionado, out var municipios))
        {
            foreach (var m in municipios) Municipios.Add(m);
        }
        else
        {
            Municipios.Add("Municipio 1");
            Municipios.Add("Municipio 2");
        }

        MunicipioSeleccionado = Municipios.Count > 0 ? Municipios[0] : string.Empty;
    }

    private void Registrar()
    {
        if (string.IsNullOrWhiteSpace(NombreCompleto) || string.IsNullOrWhiteSpace(Documento))
        {
            MensajeEstado = "⚠ Complete los campos obligatorios: nombre y documento.";
            MostrarMensaje = true;
            return;
        }

        MensajeEstado = $"✓ Beneficiario \"{NombreCompleto}\" registrado correctamente.";
        MostrarMensaje = true;
    }

    private void GuardarBorrador()
    {
        MensajeEstado = "Borrador guardado.";
        MostrarMensaje = true;
    }

    private void Cancelar()
    {
        NombreCompleto = string.Empty;
        Documento = string.Empty;
        FechaNacimiento = null;
        Ocupacion = string.Empty;
        DireccionDetallada = string.Empty;
        EsMadreSoltera = false;
        HogarPobreza = false;
        VictimaViolencia = false;
        PersonaDiscapacidad = false;
        AdultoMayorSinPension = false;
        PersonaRetornada = false;
        AutorizaDatos = true;
        NecesitaAlimentacion = false;
        NecesitaEducacion = false;
        NecesitaSalud = false;
        Observaciones = string.Empty;
        MostrarMensaje = false;
    }

    // ── INotifyPropertyChanged ────────────────────────────────────────
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
