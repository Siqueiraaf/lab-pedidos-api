# Lab Pedidos API

API para controle de pedidos de um laboratório de prótese dentária:
cadastro de dentistas/clientes, pedidos, itens, status e prazos.

## Por que este projeto?
Vou juntar minha experiência anterior em laboratório de prótese dentária com
minha experiência em desenvolvimento backend com C# e ASP.NET Core.

## Stack planejada
- C# / ASP.NET Core (APIs REST)
- Entity Framework Core + SQL Server
- Swagger/OpenAPI
- xUnit (testes)
- Docker

## Endpoints

Documento OpenAPI (em desenvolvimento): `GET /openapi/v1.json`

| Método | Rota | O que faz | Respostas |
| --- | --- | --- | --- |
| GET | `/pedidos` | Lista os pedidos | 200 |
| GET | `/pedidos/{id}` | Busca um pedido | 200, 404 |
| POST | `/pedidos` | Cria um pedido | 201, 400 |
| PATCH | `/pedidos/{id}/status` | Altera o status | 200, 400, 404 |

Exemplo de criação:

    POST /pedidos
    {
      "dentistaId": "<id do dentista>",
      "prazoEntrega": "2026-12-29",
      "observacoes": "Pedido criado pela API",
      "itens": [
        { "tipoTrabalho": "Implante", "quantidade": 1 },
        { "tipoTrabalho": "ProvaCera", "quantidade": 2 }
      ]
    }

Resposta: 201 com `status: "Recebido"` e `valorTotal: ***`.
Erro de validação ou de regra de negócio: 400 com `{ "erro": "..." }`.
Pedido inexistente: 404 com `{ "erro": "Pedido não encontrado." }`.

## Status
- Dia 1: entidades, LINQ, async/await e repositório em memória.
- Dia 2: API com GET, POST, PATCH de status e documentação OpenAPI
