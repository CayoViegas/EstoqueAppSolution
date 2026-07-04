using System;
using System.Collections.Generic;
using System.Text;

namespace EstoqueApp.Models
{
    internal class Produto
    {
        public int Id { get; set; }
        public string Localizacao { get; set; }
        public string Categoria { get; set; }
        public string Dimensao { get; set; }
        public string TipoEmbalagem { get; set; }

        public int QuantidadeUnidadesTotal { get; set; }
        public int UnidadesPorFardo { get; set; }

        public string Sobra { get; set; }
        public string Observacoes { get; set; }

        public string CorHexDecimalCard { get; set; }
        public string CorHexDecimalTexto { get; set; }

        public string QuantidadeFormatadaExibicao
        {
            get
            {
                if (UnidadesPorFardo <= 1)
                {
                    return $"{QuantidadeUnidadesTotal} un/pcts";
                }

                int fardosFechados = QuantidadeUnidadesTotal / UnidadesPorFardo;
                int unidadesSoltas = QuantidadeUnidadesTotal % UnidadesPorFardo;

                if (unidadesSoltas == 0)
                    return $"{fardosFechados} Fardo(s)";

                return $"{fardosFechados} Fardo(s) e {unidadesSoltas} un. soltas";
            }
        }
    }
}
