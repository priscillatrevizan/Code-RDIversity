# Cardápio Digital - Aula 6

Este programa é um exemplo simples de um cardápio digital implementado em C# para console, desenvolvido na aula 6.

## Funcionamento

Ao executar o programa, o usuário verá um menu com quatro opções de produtos:
- Hambúrguer
- Pizza
- Refrigerante
- Batata Frita

O usuário pode digitar o número correspondente ao produto para adicioná-lo ao pedido. O valor de cada produto será somado ao total do pedido.

Para finalizar o pedido, basta digitar 'f'. O programa então exibe o valor total acumulado.

O programa utiliza estrutura de repetição (`while`) para permitir que o usuário adicione vários itens ao pedido até decidir finalizar. Também faz uso do comando `switch case` para identificar o produto escolhido e do método `int.TryParse` para validar a entrada do usuário. A execução ocorre totalmente via console, com interação por meio de entradas e saídas de texto.

## Como usar
1. Execute o programa.
2. Digite o número do item desejado e pressione Enter.
3. Repita o processo para adicionar mais itens.
4. Digite 'f' para finalizar e ver o total do pedido.

## Requisitos
- .NET 10
- C# 14.0

Este exemplo é didático e pode ser expandido para incluir mais funcionalidades, como cadastro de produtos, persistência de dados, entre outros.