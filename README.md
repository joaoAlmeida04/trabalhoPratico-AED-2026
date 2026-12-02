# Sistema de Logística e Gestão de Entregas

Trabalho Prático 02/2026 da disciplina **Algoritmos e Estruturas de Dados**, PUC Minas.

Sistema em modo texto (console), desenvolvido em **C#**, que simula o fluxo de pedidos de um centro de distribuição urbano. O projeto aplica estruturas de dados abstratas implementadas manualmente e usa collections apenas onde o enunciado permite.

## Funcionalidades

- **Gerenciar Estoque**: cadastro de produtos, consulta por código SKU (O(1)) e controle de estoque.
- **Montar Rotas**: criação de rotas de entrega com pacotes em Lista Duplamente Encadeada, inserção, remoção, busca e reordenação de prioridade.
- **Processar Fila de Despacho**: pedidos despachados no regime FIFO, com possibilidade de receber novos pedidos durante o carregamento.
- **Consultar Histórico**: navegação pelas últimas quadras percorridas, com opção de desfazer, guardadas em uma Pilha de até 10 endereços.
- **Busca por categoria**: pesquisa indexada em Árvore Binária de Busca (O(log n)).
- **Ordenação na saída**: resultados de rotas e buscas podem ser ordenados por nome/cliente ou por peso/valor, sem alterar a estrutura principal.
- **Log de ações**: todas as operações críticas são registradas em `log_logistica.txt`.

## Estruturas de dados

| Estrutura | Implementação | Uso no sistema |
|---|---|---|
| Dicionário (hash) | Collection `Dictionary<string, Produto>` | Catálogo de produtos, busca por SKU em O(1) |
| Pilha | Manual | Histórico de navegação (LIFO, máximo 10 endereços) |
| Lista Duplamente Encadeada | Manual | Pacotes da rota de entrega, com ponteiros anterior e próximo |
| Fila | Manual | Fila de despacho de pedidos (FIFO) |
| Árvore Binária de Busca | Manual | Busca secundária por categoria |
| Algoritmo de ordenação | Manual | Ordenação temporária da saída |

## Estrutura do repositório

```
trabalhoPratico-AED-2026/
├── README.md
├── data/
│   └── estoque_inicial.csv
├── log_logistica.txt
└── src/
    ├── Program.cs
    ├── Catalogo/
    ├── Estruturas/
    │   ├── Pilha.cs
    │   ├── ListaDuplamenteEncadeada.cs
    │   ├── Fila.cs
    │   └── ArvoreBinariaBusca.cs
    ├── Logistica/
    │   ├── RotaEntrega.cs
    │   └── Pedido.cs
    ├── Ordenacao/
    ├── Modelos/
    │   └── Produto.cs
    └── Servicos/
        └── LogService.cs
```

## Formato do arquivo de estoque

O estoque inicial é carregado de um arquivo CSV, e novos produtos cadastrados durante a execução são gravados de volta nele.

```csv
codigo_sku;nome;categoria;preco;peso_gramas
SKU001;Arroz 5kg;Alimentos;24.90;5000
SKU002;Fone Bluetooth;Eletrônicos;89.90;120
```

## Como executar

Pré-requisito: [.NET SDK](https://dotnet.microsoft.com/download) instalado.

```bash
git clone https://github.com/joaoAlmeida04/trabalhoPratico-AED-2026.git
cd trabalhoPratico-AED-2026
dotnet run --project src
```

## Regras do projeto

- Código sem comentários, conforme exigido no enunciado.
- Estruturas manuais implementadas sem as collections nativas do C#, exceto o catálogo.
- Apenas comandos e conceitos vistos em sala de aula.

## Equipe

| Integrante | Responsabilidades |
|---|---|
| João Vitor | Catálogo, leitura e gravação do CSV, ordenação manual, log |
| Amanda Avelino | Lista Duplamente Encadeada, Pilha, rotas e pedidos |
| Gabriel Chaves | Fila de despacho, Árvore Binária de Busca, menus de consulta |

## Status

- [ ] Modelo `Produto` e catálogo
- [ ] Leitura e gravação do CSV
- [ ] Lista Duplamente Encadeada
- [ ] Pilha de histórico
- [ ] Rotas de entrega
- [ ] Fila de despacho
- [ ] Árvore Binária de Busca
- [ ] Algoritmo de ordenação
- [ ] Log de ações
- [ ] Interface de console


Divisão de Tarefas:

<img width="832" height="373" alt="image" src="https://github.com/user-attachments/assets/d474e21a-cd1a-4aa7-b2c6-ef2611a1da48" />
