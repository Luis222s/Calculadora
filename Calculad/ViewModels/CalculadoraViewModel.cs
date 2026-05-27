using Calculad.Commands;
using Calculad.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;

namespace Calculad.ViewModels
{
    public class CalculadoraViewModel :
        INotifyPropertyChanged
    {
        private readonly ICalculadoraService _service;

        private string numero1;

        public string Numero1
        {
            get => numero1;

            set
            {
                numero1 = value;
                OnPropertyChanged(nameof(Numero1));
            }
        }

        private string numero2;

        public string Numero2
        {
            get => numero2;

            set
            {
                numero2 = value;
                OnPropertyChanged(nameof(Numero2));
            }
        }

        private string resultado;

        public string Resultado
        {
            get => resultado;

            set
            {
                resultado = value;
                OnPropertyChanged(nameof(Resultado));
            }
        }

        public ICommand SumarCommand { get; }

        public ICommand RestarCommand { get; }

        public ICommand MultiplicarCommand { get; }

        public ICommand DividirCommand { get; }

        public ICommand LimpiarCommand { get; }

        public CalculadoraViewModel(
            ICalculadoraService service)
        {
            _service = service;

            SumarCommand =
                new RelayCommand(_ => Sumar());

            RestarCommand =
                new RelayCommand(_ => Restar());

            MultiplicarCommand =
                new RelayCommand(_ => Multiplicar());

            DividirCommand =
                new RelayCommand(_ => Dividir());

            LimpiarCommand =
                new RelayCommand(_ => Limpiar());
        }

        private bool Convertir(
        out double n1,
        out double n2)
        {
            n1 = 0;
            n2 = 0;

            bool numero1Valido =
                double.TryParse(
                    Numero1,
                    out n1);

            bool numero2Valido =
                double.TryParse(
                    Numero2,
                    out n2);

            return numero1Valido
                   && numero2Valido;
        }

        private void Sumar()
        {
            if (Convertir(out double a, out double b))
                Resultado =
                    _service.Sumar(a, b)
                    .ToString();
        }

        private void Restar()
        {
            if (Convertir(out double a, out double b))
                Resultado =
                    _service.Restar(a, b)
                    .ToString();
        }

        private void Multiplicar()
        {
            if (Convertir(out double a, out double b))
                Resultado =
                    _service.Multiplicar(a, b)
                    .ToString();
        }

        private void Dividir()
        {
            try
            {
                if (Convertir(
                    out double a,
                    out double b))
                {
                    Resultado =
                        _service.Dividir(a, b)
                        .ToString();
                }
            }
            catch (Exception ex)
            {
                Resultado = ex.Message;
            }
        }

        private void Limpiar()
        {
            Numero1 = "";

            Numero2 = "";

            Resultado = "";
        }

        public event PropertyChangedEventHandler
            PropertyChanged;

        private void OnPropertyChanged(
            string propiedad)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(
                    propiedad));
        }
    }
}
