# 🛒 Sistema de Gestão de Vendas e Estoque

Um sistema de console desenvolvido em C# para auxiliar na gestão de comissões de vendedores, controle de estoque e cálculo de juros por atraso.

## 🚀 Funcionalidades

O sistema possui um menu interativo com 3 funções principais:

1.  **Cálculo de Comissões:**
    * Lê um arquivo de vendas (`vendas.json`).
    * Aplica regras de negócio:
        * Vendas < R$ 100,00: Sem comissão.
        * Vendas >= R$ 100,00: 1% de comissão.
        * Vendas >= R$ 500,00: 5% de comissão.
    * Exibe o total a pagar por vendedor.

2.  **Gestão de Estoque (Com Persistência):**
    * Lê o estoque atual (`estoque.json`).
    * Permite dar entrada (+) ou saída (-) em produtos pelo código.
    * Gera um ID único de transação (GUID).
    * **Salva automaticamente** o novo saldo no arquivo JSON.

3.  **Calculadora de Juros:**
    * Calcula juros simples baseados em data de vencimento.
    * Multa fixa de 2.5% ao dia.

## 📦 Pré-requisitos

* [.NET SDK](https://dotnet.microsoft.com/download) instalado.
* Uma IDE como Visual Studio, JetBrains Rider ou VS Code.

## 🛠️ Como Executar

1.  **Clone o repositório:**
    ```bash
    git clone [https://github.com/lucas-marchi/DesafioFinanceiro.git](https://github.com/lucas-marchi/DesafioFinanceiro.git)
    ```

2.  **Abra o projeto** na sua IDE de preferência.

3.  **Verifique os Arquivos de Dados:**
    Certifique-se de que os arquivos `vendas.json` e `estoque.json` estão na mesma pasta onde o executável será gerado (ou na raiz do projeto, dependendo da configuração da sua IDE).

    <details>
    <summary>📄 Exemplo do arquivo vendas.json (Clique para ver)</summary>

    ```json
    {
      "vendas": [
        { "vendedor": "João Silva", "valor": 1200.50 },
        { "vendedor": "Maria Souza", "valor": 90.75 }
      ]
    }
    ```
    </details>

    <details>
    <summary>📦 Exemplo do arquivo estoque.json (Clique para ver)</summary>

    ```json
    {
      "estoque": [
        { "codigoProduto": 101, "descricaoProduto": "Caneta Azul", "estoque": 150 },
        { "codigoProduto": 102, "descricaoProduto": "Caderno", "estoque": 75 }
      ]
    }
    ```
    </details>

4.  **Execute o projeto** (F5 ou `dotnet run`).

## 💻 Tecnologias Utilizadas

* C# (Linguagem Principal)
* .NET (Framework)
* System.Text.Json (Manipulação de dados)
* System.IO (Leitura e Escrita de arquivos)
* LINQ (Consultas em listas)
