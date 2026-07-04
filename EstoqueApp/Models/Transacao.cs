using System;
using System.Collections.Generic;
using System.Text;

namespace EstoqueApp.Models
{
    internal class Transacao
    {
        public int Id { get; set; }
        public int ProdutoId { get; set; }
        public string CategoriaProduto { get; set; }
        public string DimensaoProduto { get; set; }

        public string TipoMovimentacao { get; set; }
        public int QuantidadeUnidades { get; set; }
        public DateTime DataHora { get; set; }

        public string LoteValeId { get; set; }
        public bool FoiDesfeita { get; set; }
    }
}
