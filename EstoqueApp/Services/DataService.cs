using LiteDB;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using EstoqueApp.Models;

namespace EstoqueApp.Services
{
    public class DataService
    {
        private readonly string _dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "estoque.db");

        public DataService()
        {
            using (var db = new LiteDatabase(_dbPath))
            {
                var colProdutos = db.GetCollection<Produto>("produtos");
                colProdutos.EnsureIndex(x => x.Categoria);
                colProdutos.EnsureIndex(x => x.Dimensao);

                var colTransacoes = db.GetCollection<Transacao>("transacoes");
                colTransacoes.EnsureIndex(x => x.LoteValeId);
            }
        }

        public List<Produto> ObterTodosProdutos()
        {
            using (var db = new LiteDatabase(_dbPath))
            {
                return db.GetCollection<Produto>("produtos").FindAll().ToList();
            }
        }

        public void SalvarProduto(Produto produto)
        {
            using (var db = new LiteDatabase(_dbPath))
            {
                var col = db.GetCollection<Produto>("produtos");
                if (produto.Id == 0)
                    col.Insert(produto);
                else
                    col.Update(produto);
            }
        }

        public void ProcessarVale(string loteValeId, string tipoMovimentacao, List<(Produto produto, int quantidadeMovimentada)> itensDoVale)
        {
            using (var db = new LiteDatabase(_dbPath))
            {
                if (db.BeginTrans())
                {
                    try
                    {
                        var colProdutos = db.GetCollection<Produto>("produtos");
                        var colTransacoes = db.GetCollection<Transacao>("transacoes");

                        foreach (var item in itensDoVale)
                        {
                            var produtoBanco = colProdutos.FindById(item.produto.Id);
                            if (produtoBanco == null) continue;

                            if (tipoMovimentacao.ToUpper() == "SAÍDA")
                            {
                                produtoBanco.QuantidadeUnidadesTotal -= item.quantidadeMovimentada;
                                if (produtoBanco.QuantidadeUnidadesTotal < 0) produtoBanco.QuantidadeUnidadesTotal = 0;
                            }
                            else if (tipoMovimentacao.ToUpper() == "ENTRADA")
                            {
                                produtoBanco.QuantidadeUnidadesTotal += item.quantidadeMovimentada;
                            }

                            colProdutos.Update(produtoBanco);

                            var novaTransacao = new Transacao
                            {
                                ProdutoId = produtoBanco.Id,
                                CategoriaProduto = produtoBanco.Categoria,
                                DimensaoProduto = produtoBanco.Dimensao,
                                TipoMovimentacao = tipoMovimentacao.ToUpper(),
                                QuantidadeUnidades = item.quantidadeMovimentada,
                                DataHora = DateTime.Now,
                                LoteValeId = loteValeId,
                                FoiDesfeita = false
                            };
                            colTransacoes.Insert(novaTransacao);
                        }

                        db.Commit();
                    }
                    catch (Exception)
                    { 
                        db.Rollback();
                        throw;
                    }
                }
            }
        }

        public bool DesfazerVale(string loteValeId)
        {
            using (var db = new LiteDatabase(_dbPath))
            {
                var colTransacoes = db.GetCollection<Transacao>("transacoes");
                var colProdutos = db.GetCollection<Produto>("produtos");

                var transacoesDoVale = colTransacoes.Find(x => x.LoteValeId == loteValeId && !x.FoiDesfeita).ToList();

                if (!transacoesDoVale.Any()) return false;

                if (db.BeginTrans())
                {
                    try
                    {
                        foreach (var transacao in transacoesDoVale)
                        {
                            var produto = colProdutos.FindById(transacao.ProdutoId);
                            if (produto == null) continue;

                            if (transacao.TipoMovimentacao == "SAÍDA")
                            {
                                produto.QuantidadeUnidadesTotal += transacao.QuantidadeUnidades;
                            }
                            else if (transacao.TipoMovimentacao == "ENTRADA")
                            {
                                produto.QuantidadeUnidadesTotal -= transacao.QuantidadeUnidades;
                                if (produto.QuantidadeUnidadesTotal < 0) produto.QuantidadeUnidadesTotal = 0;
                            }

                            colProdutos.Update(produto);

                            transacao.FoiDesfeita = true;
                            colTransacoes.Update(transacao);
                        }

                        db.Commit();
                        return true;
                    }
                    catch (Exception)
                    { 
                        db.Rollback();
                        throw;
                    }
                }
                return false;
            }
        }

        public List<Transacao> ObterHistoricoTransacoes()
        {
            using (var db = new LiteDatabase(_dbPath))
            { 
                return db.GetCollection<Transacao>("transacoes")
                    .FindAll()
                    .OrderByDescending(x => x.DataHora)
                    .ToList();
            }
        }

        public void ExcluirProduto(int id)
        {
            using (var db = new LiteDatabase(_dbPath))
            {
                var col = db.GetCollection<Produto>("produtos");
                col.Delete(id);
            }
        }
    }
}
