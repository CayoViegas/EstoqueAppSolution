using System;
using System.Windows;
using System.Windows.Controls;
using EstoqueApp.Models;

namespace EstoqueApp
{
    public partial class ProdutoWindow : Window
    {
        public Produto ProdutoResultado { get; private set; }

        public ProdutoWindow()
        {
            InitializeComponent();
            lblTituloJanela.Text = "CADASTRAR NOVO PRODUTO";
            cmbLocalizacao.SelectedIndex = 0;
        }

        public ProdutoWindow(Produto produtoParaEditar)
        {
            InitializeComponent();

            ProdutoResultado = produtoParaEditar;
            lblTituloJanela.Text = "EDITAR PRODUTO";

            txtCategoria.Text = produtoParaEditar.Categoria;
            txtDimensao.Text = produtoParaEditar.Dimensao;
            txtTipoEmbalagem.Text = produtoParaEditar.TipoEmbalagem;
            txtQtdTotal.Text = produtoParaEditar.QuantidadeUnidadesTotal.ToString();
            txtUnidadesFardo.Text = produtoParaEditar.UnidadesPorFardo.ToString();
            txtSobra.Text = produtoParaEditar.Sobra;
            txtObservacoes.Text = produtoParaEditar.Observacoes;
            txtCorCard.Text = produtoParaEditar.CorHexDecimalCard ?? "#FFFFFF";
            txtCorTexto.Text = produtoParaEditar.CorHexDecimalTexto ?? "#212529";

            foreach (ComboBoxItem item in cmbLocalizacao.Items)
            {
                if (item.Content.ToString() == produtoParaEditar.Localizacao)
                {
                    cmbLocalizacao.SelectedItem = item;
                    break;
                }
            }
        }

        private void BtnCorRapida_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button botaoClicado && botaoClicado.Tag is string configuracaoCores)
            {
                var cores = configuracaoCores.Split('|');
                if (cores.Length == 2)
                {
                    txtCorCard.Text = cores[0]; // Aplica o Hexadecimal do Card na caixa
                    txtCorTexto.Text = cores[1]; // Aplica o Hexadecimal do Texto na caixa
                }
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
            ProdutoResultado.Localizacao = (cmbLocalizacao.SelectedItem as ComboBoxItem)?.Content.ToString();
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