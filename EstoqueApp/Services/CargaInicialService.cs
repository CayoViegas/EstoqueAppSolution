using EstoqueApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EstoqueApp.Services
{
    public class CargaInicialService
    {
        public static void SemearDadosIniciais(DataService dataService)
        { 
            var produtosExistentes = dataService.ObterTodosProdutos();

            if (produtosExistentes.Any())
            {
                return;
            }

            var produtosDeTeste = new List<Produto>
            {
                new Produto
                {
                    Localizacao = "TÉRREO",
                    Categoria = "PP",
                    Dimensao = "30x40x0,10",
                    TipoEmbalagem = "10kg",
                    QuantidadeUnidadesTotal = 150,
                    UnidadesPorFardo = 1,
                    Sobra = "",
                    Observacoes = "",
                    CorHexDecimalCard = "#D4EDDA",
                    CorHexDecimalTexto = "#212529"
                },

                new Produto
                { 
                    Localizacao = "3º ANDAR",
                    Categoria = "Boca de Palhaço",
                    Dimensao = "25x35x0,10",
                    TipoEmbalagem = "c/ 500",
                    QuantidadeUnidadesTotal = 42,
                    UnidadesPorFardo = 1,
                    Sobra = "100 un",
                    Observacoes = "Gratidão",
                    CorHexDecimalCard = "#FF04D6",
                    CorHexDecimalTexto = "#000000"
                },

                new Produto
                { 
                    Localizacao = "SUBSOLO",
                    Categoria = "Fitilho",
                    Dimensao = "Fardo",
                    TipoEmbalagem = "c/ 12 rolos",
                    QuantidadeUnidadesTotal = 26,
                    UnidadesPorFardo = 12,
                    Sobra = "",
                    Observacoes = "Produto Novo",
                    CorHexDecimalCard = "#FFFFFF",
                    CorHexDecimalTexto = "#212529"
                }
            };

            foreach (var produto in produtosDeTeste)
            { 
                dataService.SalvarProduto(produto);
            }

            var produtosSalvos = dataService.ObterTodosProdutos();
            var fitilhoSalvo = produtosSalvos.FirstOrDefault(x => x.Categoria == "Fitilho");

            if (fitilhoSalvo != null)
            {
                var itensValeTeste = new List<(Produto produto, int quantidadeMovimentada)>
                {
                    (fitilhoSalvo, 26)
                };

                dataService.ProcessarVale("VALE-TESTE-001", "ENTRADA", itensValeTeste);
            }
        }
    }
}
