using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using EstoqueApp.Models;
using EstoqueApp.Services;

namespace EstoqueApp
{
    public partial class MainWindow : Window
    {
        private readonly DataService _dataService;

        private ObservableCollection<Produto> _produtosExibicao;
        private System.Collections.Generic.List<Produto> _todosProdutosBanco;

        public MainWindow()
        {
            InitializeComponent();

            _dataService = new DataService();
            CargaInicialService.SemearDadosIniciais(_dataService);

            CarregarEstoqueNaTela();
        }

        private void CarregarEstoqueNaTela()
        {
            _todosProdutosBanco = _dataService.ObterTodosProdutos();
            _produtosExibicao = new ObservableCollection<Produto>(_todosProdutosBanco);

            ListaProdutos.ItemsSource = _produtosExibicao;
        }

        private void txtBusca_TextChanged(object sender, TextChangedEventArgs e)
        {
            var termo = txtBusca.Text.ToLower();

            var filtrados = _todosProdutosBanco.Where(p =>
                (p.Categoria != null && p.Categoria.ToLower().Contains(termo)) ||
                (p.Dimensao != null && p.Dimensao.ToLower().Contains(termo)) ||
                (p.Localizacao != null && p.Localizacao.ToLower().Contains(termo)) ||
                (p.Sobra != null && p.Sobra.ToLower().Contains(termo)) ||
                (p.Observacoes != null && p.Observacoes.ToLower().Contains(termo))
            ).ToList();

            _produtosExibicao.Clear();
            foreach (var item in filtrados)
            {
                _produtosExibicao.Add(item);
            }
        }
    }

    public class HexToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value is string hex && !string.IsNullOrEmpty(hex))
            {
                try
                {
                    return (SolidColorBrush)new BrushConverter().ConvertFrom(hex);
                }
                catch { }
            }

            return parameter?.ToString() == "Texto" ? new SolidColorBrush(Color.FromRgb(33, 37, 41)) : Brushes.White;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture) => null;
    }
}