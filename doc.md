# Modelo de domínio — LabPedidos

Atualizado em 18/12/2026, refletindo o que já está implementado.

## Entidades

- **Dentista/Cliente:** Id, Nome, CRO (opcional), Telefone, Email
- **Pedido:** Id, DentistaId, DataEntrada, PrazoEntrega, Status, Observacoes (opcional), Itens, ValorTotal (soma dos itens)
- **ItemPedido:** Id, TipoTrabalho (enum), Quantidade, ValorUnitario, ValorTotal (Quantidade × ValorUnitario)

## Enums

- **StatusPedido:** Recebido, EmProducao, Prova, Finalizado, Entregue, Cancelado
- **TipoTrabalho:** CoroaZirconia, ProteseTotal, ProvaCera, Implante, Faceta

## Tabela de preços

O preço de cada trabalho mora num lugar só, no método `PrecoBase()` junto do enum `TipoTrabalho`:

| TipoTrabalho | Preço base |
|---|---|
| CoroaZirconia | R$ 450 |
| ProteseTotal | R$ 900 |
| ProvaCera | R$ 80 |
| Implante | R$ 600 |
| Faceta | R$ 350 |

Quem cria um `ItemPedido` informa só tipo e quantidade. O `ValorUnitario` é copiado da tabela no momento da criação e fica guardado no item, como foto do preço do dia do pedido: mudar a tabela depois não altera pedidos antigos.

## Regras

- Pedido novo começa como Recebido.
- Prazo de entrega não pode ser anterior à data de entrada.
- Pedido Entregue não volta para produção.
- Não é possível adicionar itens a um pedido Entregue ou Cancelado.
- Quantidade do item deve ser maior que zero.
- Nome do dentista é obrigatório.

## Exceções

Exceções do domínio centralizadas em `Excecoes/GlobalException.cs`:

- `DomainException` — base de todas.
- `ValidacaoException` — dado inválido (ex.: prazo anterior à entrada).
- `RegraNegocioException` — operação proibida pela regra (ex.: adicionar item a pedido entregue).

Na API, `DomainException` vira resposta HTTP 400 com a mensagem do domínio.

## Repositório

- `IPedidoRepositorio` (interface, métodos assíncronos): `AdicionarAsync`, `ListarAsync`, `BuscarPorIdAsync` retornando `Pedido?`.
- Implementação atual: `PedidoRepositorioEmMemoria`, lista em memória.
- Semana 3: mesma interface com EF Core + SQL Server, sem o resto do código perceber.

## Endpoints da API

Base local atual: `http://localhost:63527` (portas do `launchSettings.json`).

- `GET /pedidos` — lista os pedidos.
- `GET /pedidos/{id}` — busca um pedido; 404 se não existir.
- `POST /pedidos` — cria pedido a partir de DTO (dentistaId, prazoEntrega, observacoes, itens com tipoTrabalho e quantidade); 201 com o pedido criado, 400 em erro de domínio.
- `PATCH /pedidos/{id}/status` — altera o status; 404 se o pedido não existir, 400 para status inválido ou transição proibida.

## Estado atual

- Semana 1: entidades, LINQ, async/await, interfaces e nullable concluídos.
- Semana 2: API ASP.NET Core respondendo GET, POST e PATCH de status, com repositório em memória.
- Próximo passo: Semana 3, persistência com EF Core e SQL Server.
