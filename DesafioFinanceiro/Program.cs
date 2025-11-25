using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace SistemaGestao
{
    public class Venda
    {
        public string vendedor { get; set; }
        public decimal valor { get; set; }
    }

    public class ListaVendas
    {
        public List<Venda> vendas { get; set; }
    }

    public class Produto
    {
        public int codigoProduto { get; set; }
        public string descricaoProduto { get; set; }
        public int estoque { get; set; }
    }

    public class ListaEstoque
    {
        public List<Produto> estoque { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                Console.WriteLine("=== SISTEMA INTEGRADO ===");
                Console.WriteLine("1 - Calcular Comissões");
                Console.WriteLine("2 - Movimentar Estoque");
                Console.WriteLine("3 - Calcular Juros (Multa Diária)"); // NOVA OPÇÃO
                Console.WriteLine("4 - Sair");
                Console.Write("Escolha uma opção: ");

                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        CalcularComissoes();
                        PararTela();
                        break;
                    case "2":
                        GerenciarEstoque();
                        PararTela();
                        break;
                    case "3":
                        CalcularJuros();
                        PararTela();
                        break;
                    case "4":
                        continuar = false;
                        break;
                    default:
                        Console.WriteLine("Opção inválida.");
                        PararTela();
                        break;
                }
            }
        }

        static void PararTela()
        {
            Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
            Console.ReadKey();
        }

        static void CalcularJuros()
        {
            Console.WriteLine("\n--- Calculadora de Multa por Atraso ---");
            Console.WriteLine("Regra: 2.5% de multa por dia de atraso.");

            try
            {
                Console.Write("Digite o valor original do boleto/conta: R$ ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal valorOriginal))
                {
                    Console.WriteLine("Valor inválido.");
                    return;
                }

                Console.Write("Digite a data de vencimento (ex: 25/12/2023): ");
                if (!DateTime.TryParse(Console.ReadLine(), out DateTime dataVencimento))
                {
                    Console.WriteLine("Data inválida.");
                    return;
                }

                DateTime dataHoje = DateTime.Today;

                TimeSpan diferenca = dataHoje - dataVencimento;
                int diasAtraso = diferenca.Days;

                Console.WriteLine($"\nData Hoje: {dataHoje.ToShortDateString()}");

                if (diasAtraso > 0)
                {
                    decimal taxaDiaria = 0.025m;
                    decimal valorJuros = valorOriginal * taxaDiaria * diasAtraso;
                    decimal valorTotal = valorOriginal + valorJuros;

                    Console.WriteLine($"Status: EM ATRASO de {diasAtraso} dias.");
                    Console.WriteLine($"Valor Juros: {valorJuros.ToString("C")}");
                    Console.WriteLine($"---------------------------------");
                    Console.WriteLine($"TOTAL A PAGAR: {valorTotal.ToString("C")}");
                }
                else
                {
                    Console.WriteLine("Status: EM DIA (Sem juros).");
                    Console.WriteLine($"TOTAL A PAGAR: {valorOriginal.ToString("C")}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao calcular: {ex.Message}");
            }
        }

        static void GerenciarEstoque()
        {
            string arquivoEstoque = "estoque.json";

            if (!File.Exists(arquivoEstoque))
            {
                Console.WriteLine("Arquivo 'estoque.json' não encontrado.");
                return;
            }

            try
            {
                string jsonConteudo = File.ReadAllText(arquivoEstoque);
                var opcoesLeitura = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                ListaEstoque dadosEstoque = JsonSerializer.Deserialize<ListaEstoque>(jsonConteudo, opcoesLeitura);

                Console.WriteLine("\n-Produtos Disponíveis-");
                foreach (var p in dadosEstoque.estoque)
                {
                    Console.WriteLine($"Cód: {p.codigoProduto} | {p.descricaoProduto} | Qtd Atual: {p.estoque}");
                }

                Console.WriteLine("\n-Nova Movimentação-");
                
                Console.Write("Digite o CÓDIGO do produto para movimentar: ");
                if (!int.TryParse(Console.ReadLine(), out int codigoDigitado))
                {
                    Console.WriteLine("Código inválido!");
                    return;
                }

                Produto produtoSelecionado =
                    dadosEstoque.estoque.FirstOrDefault(p => p.codigoProduto == codigoDigitado);

                if (produtoSelecionado == null)
                {
                    Console.WriteLine("Produto não encontrado!");
                    return;
                }
                
                Console.WriteLine($"Produto: {produtoSelecionado.descricaoProduto}");
                Console.Write("Digite a quantidade (positivo=Entrada, negativo=Saída): ");
                if (!int.TryParse(Console.ReadLine(), out int quantidade))
                {
                    Console.WriteLine("Quantidade inválida!");
                    return;
                }

                Console.Write("Digite uma descrição (ex: Venda, Compra): ");
                string descricaoMovimentacao = Console.ReadLine();
                
                int estoqueAnterior = produtoSelecionado.estoque;
                produtoSelecionado.estoque += quantidade;
                
                var opcoesGravacao = new JsonSerializerOptions { WriteIndented = true };
                
                string novoJson = JsonSerializer.Serialize(dadosEstoque, opcoesGravacao);
                
                File.WriteAllText(arquivoEstoque, novoJson);
                
                Console.WriteLine("\n------------------------------------------------");
                Console.WriteLine("SUCESSO! Estoque atualizado e salvo.");
                Console.WriteLine($"ID Transação: {Guid.NewGuid()}");
                Console.WriteLine($"Produto: {produtoSelecionado.descricaoProduto}");
                Console.WriteLine($"Anterior: {estoqueAnterior} -> Novo: {produtoSelecionado.estoque}");
                Console.WriteLine("------------------------------------------------");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao gerenciar estoque: {ex.Message}");
            }
        }

        static void CalcularComissoes()
        {
            string arquivoVendas = "vendas.json";

            if (!File.Exists(arquivoVendas))
            {
                Console.WriteLine("Arquivo 'vendas.json' não encontrado.");
                return;
            }

            try
            {
                string jsonConteudo = File.ReadAllText(arquivoVendas);
                var opcoes = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                ListaVendas dados = JsonSerializer.Deserialize<ListaVendas>(jsonConteudo, opcoes);
                Dictionary<string, decimal> relatorioComissoes = new Dictionary<string, decimal>();

                foreach (var venda in dados.vendas)
                {
                    decimal comissaoNestaVenda = 0;
                    if (venda.valor >= 500) comissaoNestaVenda = venda.valor * 0.05m;
                    else if (venda.valor >= 100) comissaoNestaVenda = venda.valor * 0.01m;

                    if (relatorioComissoes.ContainsKey(venda.vendedor))
                        relatorioComissoes[venda.vendedor] += comissaoNestaVenda;
                    else
                        relatorioComissoes.Add(venda.vendedor, comissaoNestaVenda);
                }

                Console.WriteLine("\n-Relatório Final de Comissões-");
                foreach (var item in relatorioComissoes)
                {
                    Console.WriteLine($"Vendedor: {item.Key} | Comissão Total: {item.Value.ToString("C")}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro nas vendas: {ex.Message}");
            }
        }
    }
}