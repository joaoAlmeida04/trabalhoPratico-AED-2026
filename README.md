# Sistema de Logística e Gestão de Entregas

Trabalho Prático 02/2026 da disciplina **Algoritmos e Estruturas de Dados**, PUC Minas.

Aplicação de console em C# que acompanha um pedido desde a escolha do produto até a confirmação da entrega. Os pedidos entram na fila de despacho por ordem de chegada. Cada entregador tem sua própria rota e pode mudar a prioridade das paradas sem alterar a ordem da fila.

## Como executar

Com o .NET SDK 10 instalado, clone o repositório e execute o projeto pelo terminal. [Download do SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```bash
git clone https://github.com/joaoAlmeida04/trabalhoPratico-AED-2026.git
cd trabalhoPratico-AED-2026
dotnet run --project TrabalhoPraticoAED.csproj
```

Se já tiver o repositório, basta executar o último comando na pasta do projeto. No Visual Studio, abra `TrabalhoPraticoAED.slnx` e inicie o projeto.

## Menu principal

| Opção | O que você pode fazer |
|---|---|
| **1. Gerenciar estoque** | Cadastrar e listar produtos, consultar por SKU ou categoria e buscar por uma faixa de preço que inclui os dois limites. Os resultados de categoria e faixa podem ser ordenados por nome, peso ou preço. |
| **2. Montar rotas** | Abrir a rota pelo nome do entregador, inserir pacotes no início ou no fim, buscar, remover e mudar prioridades. Também é possível navegar entre paradas, registrar uma quadra, desfazer o último deslocamento e confirmar a entrega de um pacote despachado. |
| **3. Processar fila de despacho** | Despachar o primeiro pedido da fila ou receber outro durante o carregamento. |
| **4. Consultar histórico** | Ver o endereço atual do entregador e até dez endereços anteriores, do mais recente ao mais antigo. |
| **0. Sair** | Encerrar a execução. |

Para experimentar o fluxo completo, busque o SKU `555` (**Caneta**) no estoque. Em **Montar rotas**, escolha um entregador e insira um pacote com esse SKU, quantidade, cliente e endereço. Volte ao menu principal e despache o pedido na opção **3**. Abra a mesma rota e escolha **11. Confirmar entrega de pacote**, informando o código do pacote criado. A entrega fica registrada em `LOG/log_logistica.txt`.

## Catálogo e persistência

O cadastro e as consultas usam o mesmo arquivo [produtos_catalogo.csv](produtos_catalogo.csv), na pasta do projeto, tanto pelo terminal quanto pelo Visual Studio. Quando o programa é distribuído fora do repositório, ele procura o CSV na pasta do executável.

O arquivo usa ponto e vírgula como separador e ponto decimal no preço. O SKU é único e a busca ignora diferenças entre maiúsculas e minúsculas.

```csv
SKU;Nome;Categoria;Preco;PesoGramas
SKU-1001;Arroz Integral 1kg;Alimentos;58.39;100
555;Caneta;Material Escolar;3.00;3
```

Produtos cadastrados pelo menu são gravados no CSV e ficam disponíveis na próxima execução. O log guarda, com data e hora, ações como cadastro, enfileiramento, alteração de rota, despacho e entrega. As rotas ativas, a fila e o histórico de quadras ficam em memória durante a sessão.

## Estruturas de dados e ordenação

| Estrutura | Uso e custo |
|---|---|
| Dicionário | O catálogo usa `Dictionary<string, Produto>` para buscar por SKU em O(1) em média. |
| Lista duplamente encadeada manual | Cada rota tem uma célula sentinela e referências para a primeira e a última célula. Inserir nas pontas ou navegar para uma célula vizinha custa O(1). Buscar, remover ou mover um pacote pelo código custa O(n), incluindo a busca. |
| Pilha encadeada manual | Ao percorrer uma quadra, o endereço anterior entra no topo. Desfazer retira o topo em O(1). A pilha guarda até dez endereços por entregador. |
| Fila circular manual | Um vetor controla o início e o fim da fila FIFO. Desenfileirar custa O(1). Enfileirar custa O(1) amortizado, pois o vetor dobra de capacidade quando fica cheio. |
| Duas árvores AVL manuais | Uma indexa categorias e reúne os produtos de cada categoria em uma lista encadeada. A outra indexa preços para buscar por faixa. Recuperar os resultados custa O(log c + k) por categoria ou O(log n + k) por faixa, para c categorias, n produtos e k resultados. |
| Ordenação por inserção manual | Os menus ordenam um vetor temporário pelo critério escolhido. Na rota, os critérios são nome do cliente, peso total ou valor total do pedido. A rota preserva sua ordem de entrega. A ordenação custa O(n) no melhor caso e O(n²) no caso médio e no pior caso. |

Além do dicionário do catálogo, a consulta por faixa de preço usa `List<Produto>` para reunir os resultados antes de convertê-los em vetor. A implementação usada pelos menus para ordenar está em [Insercao.cs](MetodosOrdenacao/Insercao.cs).

## Organização do código

| Local | Conteúdo |
|---|---|
| [Program.cs](Program.cs) | Inicialização, leitura do CSV e menu principal. |
| [MenuEstoque.cs](MenuEstoque.cs) e [MenuRotas.cs](MenuRotas.cs) | Operações do estoque, das rotas, da fila e do histórico. |
| [Modelos/](Modelos/) | Catálogo, produto, pedido, pacote e rota de entrega. |
| [Estruturas/](Estruturas/) | Lista dupla, pilha, fila circular e árvores de busca. |
| [MetodosOrdenacao/](MetodosOrdenacao/) | Implementações dos algoritmos de ordenação. |
| [LOG/](LOG/) | Serviço de registro e arquivo de ações do sistema. |

## Verificação e limitações conhecidas

Na simulação pelo console, o projeto compilou em Debug e Release sem avisos ou erros. Dos 30 cenários verificados, 28 passaram, incluindo a consulta dos 101 SKUs, o cadastro com reinício, as 11 opções da rota, o despacho FIFO e o limite de dez retornos no histórico. As duas falhas ocorreram ao abrir o log e ao gravar no CSV.

- **Duas instâncias usando o mesmo log.** A primeira mantém o arquivo aberto e a segunda encerra ao iniciar. Para a apresentação, use uma instância por vez.
- **Cadastro com o CSV somente leitura.** O programa encerra ao tentar gravar o novo produto. Para cadastrar, o arquivo precisa permitir escrita.

## Regras do projeto

- Entregar o código C# sem comentários, conforme o enunciado.
- Implementar manualmente a lista dupla, a pilha, a fila e as árvores de busca.
- Usar os comandos e conceitos estudados na disciplina.

## Equipe

| Integrante | Responsabilidades |
|---|---|
| João Vitor | Catálogo, leitura e gravação do CSV, ordenação manual, log |
| Amanda Avelino | Lista Duplamente Encadeada, Pilha, rotas e pedidos |
| Gabriel Chaves | Fila de despacho, Árvore Binária de Busca, menus de consulta |

### Divisão de tarefas

<img width="832" height="373" alt="Divisão das estruturas, da lógica e dos módulos entre os três integrantes" src="https://github.com/user-attachments/assets/d474e21a-cd1a-4aa7-b2c6-ef2611a1da48" />
