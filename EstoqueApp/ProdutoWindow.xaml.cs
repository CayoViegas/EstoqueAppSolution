using System;
using System.Windows;
using System.Windows.Controls;
using EstoqueApp.Models;

namespace EstoqueApp
{
    public partial class ProdutoWindow : Window
    {
        public Produto ProdutoResultado { get; private set; }
        public bool FoiExcluido { get; private set; } = false;

        public ProdutoWindow()
        {
            InitializeComponent();
            lblTituloJanela.Text = "CADASTRAR NOVO PRODUTO";
            cmbLocalizacao.SelectedIndex = 0;
            BtnExcluir.Visibility = Visibility.Collapsed;
        }

        public ProdutoWindow(Produto produtoParaEditar)
        {
            InitializeComponent();

            ProdutoResultado = produtoParaEditar;
            lblTituloJanela.Text = "EDITAR PRODUTO";
            BtnExcluir.Visibility = Visibility.Visible;

            txtCategoria.Text = produtoParaEditar.Categoria;
            txtDimensao.Text = produtoParaEditar.Dimensao;
            txtTipoEmbalagem.Text = produtoParaEditar.TipoEmbalagem;
            txtQtdTotal.Text = produtoParaEditar.QuantidadeUnidadesTotal.ToString();
            txtUnidadesFardo.Text = produtoParaEditar.UnidadesPorFardo.ToString();
            txtSobra.Text = produtoParaEditar.Sobra;
            txtObservacoes.Text = produtoParaEditar.Observacoes;
            txtCorCard.Text = produtoParaEditar.CorHexDecimalCard ?? "#FFFFFF";
            txtCorTexto.Text = produtoParaEditar.CorHexDecimalTexto ?? "Transparent";

            cmbLocalizacao.Text = produtoParaEditar.Localizacao;
        }

        private void BtnCorPrimaria_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button botaoClicado && botaoClicado.Tag is string hexCor)
            {
                txtCorCard.Text = hexCor;
            }
        }

        private void BtnCorSecundaria_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button botaoClicado && botaoClicado.Tag is string hexCor)
            {
                txtCorTexto.Text = hexCor;
            }
        }

        private void BtnExcluir_Click(object sender, RoutedEventArgs e)
        {
            var resposta = MessageBox.Show("Deseja realmente REMOVER este produto do estoque de forma definitiva?", "Confirmação de Exclusão", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (resposta == MessageBoxResult.Yes)
            {
                FoiExcluido = true;

                ProdutoResultado.QuantidadeUnidadesTotal = -99;
                DialogResult = true;
            }
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void BtnSalvar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoria.Text) || string.IsNullOrWhiteSpace(txtDimensao.Text))
            {
                MessageBox.Show("Categoria e Dimensão são campos obrigatórios.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (ProdutoResultado == null)
            {
                ProdutoResultado = new Produto();
            }

            ProdutoResultado.Categoria = txtCategoria.Text.Trim();
            ProdutoResultado.Dimensao = txtDimensao.Text.Trim();
            ProdutoResultado.TipoEmbalagem = txtTipoEmbalagem.Text.Trim();

            ProdutoResultado.Localizacao = cmbLocalizacao.Text.Trim().ToUpper();

            ProdutoResultado.Sobra = txtSobra.Text.Trim();
            ProdutoResultado.Observacoes = txtObservacoes.Text.Trim();
            ProdutoResultado.CorHexDecimalCard = txtCorCard.Text.Trim();
            ProdutoResultado.CorHexDecimalTexto = txtCorTexto.Text.Trim();

            int.TryParse(txtQtdTotal.Text, out int qtdTotal);
            int.TryParse(txtUnidadesFardo.Text, out int unidadesFardo);

            ProdutoResultado.QuantidadeUnidadesTotal = qtdTotal;
            ProdutoResultado.UnidadesPorFardo = unidadesFardo <= 0 ? 1 : unidadesFardo;

            DialogResult = true;
        }
    }
}