using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
        private List<Produto> _todosProdutosBanco;

        private ObservableCollection<Produto> _produtosSelecaoVale;
        private ObservableCollection<ItemValeAuxiliar> _itensNoValeAtual;

        private ObservableCollection<Transacao> _historicoTransacoes;

        public MainWindow()
        {
            InitializeComponent();

            _dataService = new DataService();
            CargaInicialService.SemearDadosIniciais(_dataService);

            _itensNoValeAtual = new ObservableCollection<ItemValeAuxiliar>();
            GridItensVale.ItemsSource = _itensNoValeAtual;

            CarregarEstoqueNaTela();
        }

        private void CarregarEstoqueNaTela()
        {
            _todosProdutosBanco = _dataService.ObterTodosProdutos();

            _produtosExibicao = new ObservableCollection<Produto>(_todosProdutosBanco);
            ListaProdutos.ItemsSource = _produtosExibicao;

            _produtosSelecaoVale = new ObservableCollection<Produto>(_todosProdutosBanco);
            ListaSelecaoProdutos.ItemsSource = _produtosSelecaoVale;
        }

        private void CarregarHistoricoNaTela()
        {
            var transacoes = _dataService.ObterHistoricoTransacoes();
            _historicoTransacoes = new ObservableCollection<Transacao>(transacoes);
            DataGridHistorico.ItemsSource = _historicoTransacoes;
        }

        private void AbasPrincipais_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.Source is TabControl)
            {
                if (AbasPrincipais.SelectedIndex == 2)
                {
                    CarregarHistoricoNaTela();
                }
            }
        }

        private void txtBusca_TextChanged(object sender, TextChangedEventArgs e)
        {
            var termo = txtBusca.Text.ToLower();
            var filtrados = FiltrarProdutosDoBanco(termo);

            _produtosExibicao.Clear();
            foreach (var item in filtrados) _produtosExibicao.Add(item);
        }

        private void txtBuscaVale_TextChanged(object sender, TextChangedEventArgs e)
        {
            var termo = txtBuscaVale.Text.ToLower();
            var filtrados = FiltrarProdutosDoBanco(termo);

            _produtosSelecaoVale.Clear();
            foreach (var item in filtrados) _produtosSelecaoVale.Add(item);
        }

        private List<Produto> FiltrarProdutosDoBanco(string termo)
        {
            return _todosProdutosBanco.Where(p =>
                (p.Categoria != null && p.Categoria.ToLower().Contains(termo)) ||
                (p.Dimensao != null && p.Dimensao.ToLower().Contains(termo)) ||
                (p.Localizacao != null && p.Localizacao.ToLower().Contains(termo)) ||
                (p.Sobra != null && p.Sobra.ToLower().Contains(termo)) ||
                (p.Observacoes != null && p.Observacoes.ToLower().Contains(termo))
            ).ToList();
        }

        private void BtnAdicionarAoVale_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is Produto produtoSelecionado)
            {
                var itemExistente = _itensNoValeAtual.FirstOrDefault(x => x.Id == produtoSelecionado.Id);

                if (itemExistente != null)
                {
                    itemExistente.QuantidadeMovimentada += 1;
                }
                else
                {
                    _itensNoValeAtual.Add(new ItemValeAuxiliar
                    {
                        Id = produtoSelecionado.Id,
                        Categoria = produtoSelecionado.Categoria,
                        Dimensao = produtoSelecionado.Dimensao,
                        ProdutoOriginal = produtoSelecionado,
                        QuantidadeMovimentada = 1
                    });
                }
            }
        }

        private void BtnAumentar_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is ItemValeAuxiliar item)
            {
                item.QuantidadeMovimentada += 1;
            }
        }

        private void BtnDiminuir_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is ItemValeAuxiliar item)
            {
                if (item.QuantidadeMovimentada > 1)
                {
                    item.QuantidadeMovimentada -= 1;
                }
                else
                {
                    _itensNoValeAtual.Remove(item);
                }
            }
        }

        private void BtnProcessarVale_Click(object sender, RoutedEventArgs e)
        {
            string loteId = txtIdentificadorVale.Text.Trim();

            if (string.IsNullOrEmpty(loteId) || loteId == "VALE-")
            {
                MessageBox.Show("Por favor, introduza um número ou identificador válido para este Vale.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!_itensNoValeAtual.Any())
            {
                MessageBox.Show("O Vale atual está vazio. Adicione produtos antes de processar.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string tipoMovimentacao = RadioSaida.IsChecked == true ? "SAÍDA" : "ENTRADA";

            var listaParaProcessar = new List<(Produto produto, int quantidadeMovimentada)>();
            foreach (var item in _itensNoValeAtual)
            {
                listaParaProcessar.Add((item.ProdutoOriginal, item.QuantidadeMovimentada));
            }

            try
            {
                _dataService.ProcessarVale(loteId, tipoMovimentacao, listaParaProcessar);

                MessageBox.Show($"{tipoMovimentacao} processada com sucesso! O estoque foi atualizado.", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);

                _itensNoValeAtual.Clear();
                txtIdentificadorVale.Text = "VALE-";
                txtBuscaVale.Text = "";

                CarregarEstoqueNaTela();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro crítico ao processar o Vale: {ex.Message}", "Erro de Sistema", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnNovoProduto_Click(object sender, RoutedEventArgs e)
        {
            ProdutoWindow popup = new ProdutoWindow();
            popup.Owner = this;

            if (popup.ShowDialog() == true)
            {
                Produto novoProduto = popup.ProdutoResultado;
                _dataService.SalvarProduto(novoProduto);

                MessageBox.Show("Produto cadastrado com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);

                CarregarEstoqueNaTela();
            }
        }

        private void CardProduto_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2 && sender is Border bordaDoCard && bordaDoCard.DataContext is Produto produtoSelecionado)
            {
                ProdutoWindow popup = new ProdutoWindow(produtoSelecionado);
                popup.Owner = this;

                if (popup.ShowDialog() == true)
                {
                    Produto produtoAtualizado = popup.ProdutoResultado;
                    _dataService.SalvarProduto(produtoAtualizado);

                    MessageBox.Show("Produto updated com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);

                    CarregarEstoqueNaTela();
                }
            }
        }

        private void BtnRollbackVale_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is string loteValeId)
            {
                var resposta = MessageBox.Show($"Tem certeza que deseja DESFAZER totalmente o {loteValeId}?\nEsta ação irá estornar todas as quantidades deste lote no estoque.",
                                               "Confirmação de Rollback",
                                               MessageBoxButton.YesNo,
                                               MessageBoxImage.Question);

                if (resposta == MessageBoxResult.Yes)
                {
                    bool sucesso = _dataService.DesfazerVale(loteValeId);

                    if (sucesso)
                    {
                        MessageBox.Show($"O {loteValeId} foi anulado e o estoque foi estornado com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);

                        CarregarEstoqueNaTela();
                        CarregarHistoricoNaTela();
                    }
                    else
                    {
                        MessageBox.Show("Não foi possível desfazer este Vale. Ele pode já ter sido anulado.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }
        }
    }

    public class ItemValeAuxiliar : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string Categoria { get; set; }
        public string Dimensao { get; set; }
        public Produto ProdutoOriginal { get; set; }

        private int _quantidadeMovimentada;
        public int QuantidadeMovimentada
        {
            get => _quantidadeMovimentada;
            set
            {
                if (_quantidadeMovimentada != value)
                {
                    _quantidadeMovimentada = value;
                    OnPropertyChanged(nameof(QuantidadeMovimentada));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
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

    public class ColorToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            string hex = value as string;
            if (string.IsNullOrEmpty(hex) || hex.Equals("Transparent", StringComparison.OrdinalIgnoreCase) || hex.Equals("#FFFFFF", StringComparison.OrdinalIgnoreCase))
            {
                return Visibility.Collapsed;
            }
            return Visibility.Visible;
        }
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture) => null;
    }
}