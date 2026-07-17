using System;
using System.Collections.Generic;
using System.Text;

namespace EstoqueApp.Models
{
    public class Produto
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
                    return $"{QuantidadeUnidadesTotal} pcts";
                }

                int fardosFechados = QuantidadeUnidadesTotal / UnidadesPorFardo;
                return $"{fardosFechados} Fardo(s)";
            }
        }

        public string SobraFormatadaExibicao
        {
            get
            {
                int unidadesSoltas = UnidadesPorFardo > 1 ? QuantidadeUnidadesTotal % UnidadesPorFardo : 0;

                var partes = new System.Collections.Generic.List<string>();

                if (!string.IsNullOrWhiteSpace(Sobra))
                { 
                    partes.Add(Sobra);
                }

                if (unidadesSoltas > 0)
                {
                    partes.Add($"{unidadesSoltas} un. soltas");
                }

                return partes.Count > 0 ? string.Join(" | ", partes) : "-";
            }
        }

        public int QuantidadeExibicaoPura
        {
            get
            {
                if (UnidadesPorFardo <= 1) return QuantidadeUnidadesTotal;
                return QuantidadeUnidadesTotal / UnidadesPorFardo;
            }
        }
    }
}
