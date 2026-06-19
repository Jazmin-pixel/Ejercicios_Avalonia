using ClinicaElCanton.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace ClinicaElCanton.ViewModels
{
    public partial class MainWindowViewModel : ObservableObject
    {
        [ObservableProperty]
        private DateTime fechaSeleccionada;

        [ObservableProperty]
        private string medicoSeleccionado = "Dr. Henríquez";

        [ObservableProperty]
        private bool enviarSMS = true;

        [ObservableProperty]
        private bool primeraConsulta;

        [ObservableProperty]
        private string resumen = "";

        public ObservableCollection<HorarioItem> Horarios { get; set; } = new();

        public MainWindowViewModel()
        {
            FechaSeleccionada = DateTime.Today;

            Horarios.Add(new HorarioItem { Hora = "8:00" });
            Horarios.Add(new HorarioItem { Hora = "8:30" });
            Horarios.Add(new HorarioItem { Hora = "9:00", Ocupado = true });

            Horarios.Add(new HorarioItem { Hora = "9:30" });
            Horarios.Add(new HorarioItem { Hora = "10:00", Ocupado = true });
            Horarios.Add(new HorarioItem { Hora = "10:30" });

            Horarios.Add(new HorarioItem { Hora = "11:00" });
            Horarios.Add(new HorarioItem { Hora = "11:30" });
            Horarios.Add(new HorarioItem { Hora = "14:00", Ocupado = true });

            ActualizarResumen();
        }

        partial void OnFechaSeleccionadaChanged(DateTime value)
        {
            ActualizarResumen();
        }

        partial void OnMedicoSeleccionadoChanged(string value)
        {
            ActualizarResumen();
        }

        partial void OnEnviarSMSChanged(bool value)
        {
            ActualizarResumen();
        }

        private void ActualizarResumen()
        {
            string hora = "";

            var horario = Horarios.FirstOrDefault(h => h.Seleccionado);

            if (horario != null)
                hora = horario.Hora;

            Resumen =
$@"Fecha:
{FechaSeleccionada:dd/MM/yyyy}

Hora:
{hora}

Médico:
{MedicoSeleccionado}";
        }

        [RelayCommand]
        private void Agendar()
        {
            var horario = Horarios.FirstOrDefault(h => h.Seleccionado);

            if (horario == null)
            {
                Resumen = "Debe seleccionar un horario.";
                return;
            }

            string mensaje =
$@"CITA AGENDADA CORRECTAMENTE

Fecha: {FechaSeleccionada:dd/MM/yyyy}

Hora: {horario.Hora}

Médico: {MedicoSeleccionado}";

            if (EnviarSMS)
            {
                mensaje += "\n\nRecordatorio enviado al teléfono del paciente.";
            }

            Resumen = mensaje;
        }
    }
}