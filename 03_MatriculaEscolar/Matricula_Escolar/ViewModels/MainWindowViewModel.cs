using Avalonia;
using Avalonia.Animation;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Matricula_Escolar.Models;
using System;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Matricula_Escolar.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        [ObservableProperty]
        private MatriculaModel _matricula = new();

        [ObservableProperty]
        private int _pasoActual = 1;

        [ObservableProperty] private ComboBoxItem? _parentescoSeleccionado;
        [ObservableProperty] private ComboBoxItem? _gradoSeleccionado;

        // Propiedades de texto para los ComboBox
        public string ParentescoTexto => ParentescoSeleccionado?.Content?.ToString() ?? "Madre";
        public string GradoTexto => GradoSeleccionado?.Content?.ToString() ?? "1° Grado";

        // Propiedades puentes directas para asegurar que el resumen lea el texto en tiempo real
        public string NombreCompletoEstudiante => $"{Matricula.NombresEstudiante} {Matricula.ApellidosEstudiante}".Trim();
        public string NombreCompletoAcudiente => $"{Matricula.NombresAcudiente} {Matricula.ApellidosAcudiente}".Trim();

        // --- VISIBILIDAD DE PASOS ---
        public bool MostrarPaso1 => PasoActual == 1;
        public bool MostrarPaso2 => PasoActual == 2;
        public bool MostrarPaso3 => PasoActual == 3;
        public bool MostrarPaso4 => PasoActual == 4;

        // --- COLORES DEL PROGRESO ---
        public IBrush ColorPaso1 => PasoActual >= 1 ? SolidColorBrush.Parse("#7B3FE4") : Brushes.LightGray;
        public IBrush ColorPaso2 => PasoActual >= 2 ? SolidColorBrush.Parse("#7B3FE4") : Brushes.LightGray;
        public IBrush ColorPaso3 => PasoActual >= 3 ? SolidColorBrush.Parse("#7B3FE4") : Brushes.LightGray;
        public IBrush ColorPaso4 => PasoActual >= 4 ? SolidColorBrush.Parse("#7B3FE4") : Brushes.LightGray;

        public FontWeight WeightPaso1 => PasoActual == 1 ? FontWeight.Bold : FontWeight.Normal;
        public FontWeight WeightPaso2 => PasoActual == 2 ? FontWeight.Bold : FontWeight.Normal;
        public FontWeight WeightPaso3 => PasoActual == 3 ? FontWeight.Bold : FontWeight.Normal;
        public FontWeight WeightPaso4 => PasoActual == 4 ? FontWeight.Bold : FontWeight.Normal;

        public string TextoBotonSiguiente => PasoActual == 4 ? "Finalizar Matrícula" : "Siguiente ›";

        [RelayCommand]
        private void Siguiente()
        {
            if (PasoActual < 4)
            {
                Matricula.Parentesco = ParentescoTexto;
                Matricula.GradoInscripcion = GradoTexto;

                PasoActual++;
                RefrescarVistas();
            }
            else
            {
                TerminarProcesoMatricula();
            }
        }

        [RelayCommand]
        private void Anterior()
        {
            if (PasoActual > 1)
            {
                PasoActual--;
                RefrescarVistas();
            }
        }

        [RelayCommand]
        private void Cancelar()
        {
            Matricula = new MatriculaModel();
            PasoActual = 1;
            RefrescarVistas();
        }

        private void RefrescarVistas()
        {
            OnPropertyChanged(nameof(MostrarPaso1));
            OnPropertyChanged(nameof(MostrarPaso2));
            OnPropertyChanged(nameof(MostrarPaso3));
            OnPropertyChanged(nameof(MostrarPaso4));
            OnPropertyChanged(nameof(ColorPaso1));
            OnPropertyChanged(nameof(ColorPaso2));
            OnPropertyChanged(nameof(ColorPaso3));
            OnPropertyChanged(nameof(ColorPaso4));
            OnPropertyChanged(nameof(WeightPaso1));
            OnPropertyChanged(nameof(WeightPaso2));
            OnPropertyChanged(nameof(WeightPaso3));
            OnPropertyChanged(nameof(WeightPaso4));
            OnPropertyChanged(nameof(TextoBotonSiguiente));

            // Forzamos la actualización completa de los textos del resumen al entrar al Paso 4
            if (PasoActual == 4)
            {
                OnPropertyChanged(nameof(Matricula));
                OnPropertyChanged(nameof(GradoTexto));
                OnPropertyChanged(nameof(NombreCompletoEstudiante));
                OnPropertyChanged(nameof(NombreCompletoAcudiente));
            }
        }

        private void TerminarProcesoMatricula()
        {
            var panel = new StackPanel { Spacing = 15, Margin = new Thickness(20), VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center };
            panel.Children.Add(new TextBlock { Text = "¡Inscripción Exitosa!", FontSize = 18, FontWeight = FontWeight.Bold, Foreground = Brushes.Green, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center });
            panel.Children.Add(new TextBlock { Text = $"El estudiante {Matricula.NombresEstudiante} fue registrado.", HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center });

            var btnAceptar = new Button { Content = "Aceptar", Background = SolidColorBrush.Parse("#7B3FE4"), Foreground = Brushes.White, Width = 120, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center, HorizontalContentAlignment = Avalonia.Layout.HorizontalAlignment.Center };
            panel.Children.Add(btnAceptar);

            var dialog = new Window { Title = "Completado", Width = 350, Height = 160, WindowStartupLocation = WindowStartupLocation.CenterOwner, Content = panel };
            btnAceptar.Click += (s, e) => dialog.Close();

            if (Avalonia.Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                dialog.ShowDialog(desktop.MainWindow!);
            }
        }
    }
}
