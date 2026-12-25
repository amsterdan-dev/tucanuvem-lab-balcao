# Glossário do Balcão

Este glossário registra os termos do domínio introduzidos a cada capítulo.

| Termo | Significado no projeto | Introduzido em |
| --- | --- | --- |
| Carrinho | Lista do que o cliente quer comprar; adicionar um item não separa estoque. | Capítulo 01 |
| Pedido | Solicitação confirmada pelo cliente; é o momento em que a loja decide reservar o estoque. | Capítulo 01 |
| Reserva | Separação de unidades para um pedido aceito, reduzindo o saldo disponível. | Capítulo 01 |
| Saldo disponível | Quantidade de unidades livres para reserva em um instante. | Capítulo 01 |
| API | Conjunto de operações HTTP expostas pelo backend da loja. | Capítulo 01 |
| Saúde (`/health/live`) | Verificação mínima que confirma que o processo HTTP responde, sem provar banco ou estoque. | Capítulo 01 |
| Visibilidade | Decisão de exibir ou ocultar um produto na vitrine; um produto ativo esgotado pode continuar visível. | Capítulo 03 |
| Elegibilidade para reserva (`CanReserve`) | Consulta de domínio que verifica se um produto ativo tem saldo suficiente para a quantidade pedida, sem alterar o saldo. | Capítulo 03 |
| Revisão (`Revision`) | Identificador de versão de estado gerado para o produto, preparado para controle futuro de concorrência. | Capítulo 03 |
| Fatia vertical | Entrega pequena que atravessa rota HTTP, regra de domínio e resposta JSON verificável. | Capítulo 03 |
