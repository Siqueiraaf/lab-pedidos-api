- Dentista/Cliente: Id, Nome, CRO (opcional), Telefone, Email
- Pedido: Id, DentistaId, DataEntrada, PrazoEntrega, Status, Observacoes
- ItemPedido: Id, PedidoId, TipoTrabalho (ex.: coroa, prótese total), Quantidade, Valor
- StatusPedido: Recebido, EmProducao, Prova, Finalizado, Entregue, Cancelado

Regras:
- Pedido novo começa como Recebido.
- Prazo de entrega não pode ser anterior à data de entrada.
- Pedido Entregue não volta para produção.