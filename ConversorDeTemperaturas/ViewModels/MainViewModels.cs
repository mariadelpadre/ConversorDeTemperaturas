
using ConversorDeTemperatura.Models;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace ConversorDeTemperatura.ViewModels
{
    //INotifyPropertyChanged para notificar a interface de mudanças nos dados
    public class MainViewModel : INotifyPropertyChanged
    {
        // Campos privados que armazenam os valores das propriedades públicas
        private string _input;
        private string _result;
        private Temperatura _fromUnit;
        private Temperatura _toUnit;

        // Entrada de temperatura digitada pelo usuário
        public string Input
        {
            get => _input;
            set { _input = value; OnPropertyChanged(); } // Notifica mudança na interface
        }

        // Resultado da conversão a ser exibido na interface
        public string Result
        {
            get => _result;
            set { _result = value; OnPropertyChanged(); }
        }

        // Unidade de temperatura de origem (ex: Celsius, Fahrenheit, Kelvin)
        public Temperatura FromUnit
        {
            get => _fromUnit;
            set { _fromUnit = value; OnPropertyChanged(); }
        }

        // Unidade de temperatura de destino (ex: Celsius, Fahrenheit, Kelvin)
        public Temperatura ToUnit
        {
            get => _toUnit;
            set { _toUnit = value; OnPropertyChanged(); }
        }

        // Lista de todas as unidades de temperatura disponíveis (usado para popular dropdowns na interface)
        public Array Units => Enum.GetValues(typeof(Temperatura));

        // Comando de conversão, associado ao botão de "Converter" na interface
        public ICommand ConvertCommand { get; }

        // Construtor do ViewModel, inicializa o comando com o método de conversão
        public MainViewModel()
        {
            // Associa o comando ao método ConvertTemperatura
            ConvertCommand = new Command(ConvertTemperatura);
        }

        // Método que realiza a conversão de temperatura quando o botão for clicado
        private void ConvertTemperatura()
        {
            // Tenta converter a string de entrada para número (double)
            if (double.TryParse(Input, out double value))
            {
                double converted = value;

                // Converte o valor de origem para Celsius primeiro
                switch (FromUnit)
                {
                    case Temperatura.Fahrenheit:
                        converted = (value - 32) * 5 / 9;
                        break;
                    case Temperatura.Kelvin:
                        converted = value - 273.15;
                        break;
                }

                // Converte de Celsius para a unidade de destino
                switch (ToUnit)
                {
                    case Temperatura.Fahrenheit:
                        converted = (converted * 9 / 5) + 32;
                        break;
                    case Temperatura.Kelvin:
                        converted = converted + 273.15;
                        break;
                }

                // Formata o resultado final com 2 casas decimais e adiciona a unidade
                Result = $"{converted:F2} {ToUnit}";
            }
            else
            {
                // Caso o valor de entrada seja inválido, exibe mensagem de erro
                Result = "Valor inválido.";
            }
        }

        // Evento do INotifyPropertyChanged, usado para notificar mudanças nas propriedades
        public event PropertyChangedEventHandler PropertyChanged;

        // Método auxiliar para disparar o evento de mudança de propriedade
        private void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
