# AgenciaTurismo-AT

## Ponto de Partida

Esta avaliação final tem como objetivo verificar de forma integrada as competências desenvolvidas ao longo da disciplina. O estudante deverá construir uma aplicação ASP.NET Core completa, que envolva interface web com Razor Pages, lógica de negócios com C# e acesso a banco de dados via Entity Framework Core, utilizando um banco de dados definido pelo professor ou escolhido pelo aluno caso não seja determinado.

Você está desenvolvendo uma aplicação web baseada em ASP.NET Core. O tema da aplicação, bem como as entidades envolvidas, fluxos de negócio e especificidades do domínio, serão definidos pelo professor.

### Tema ou Domínio do Sistema

Sistema de gerenciamento para uma agência de turismo que oferece pacotes turísticos, cadastro de clientes, reservas e controle de disponibilidade de destinos.

### Entidades Principais

- `Cliente`
- `CidadeDestino`
- `PaisDestino`
- `PacoteTuristico`
- `Reserva`

### Regras de Negócio Relevantes

- Um pacote turístico pode incluir vários destinos.
- Um cliente pode realizar várias reservas, mas não pode reservar o mesmo pacote mais de uma vez para a mesma data.
- Cada pacote turístico tem um número máximo de participantes; ao atingir esse número, novas reservas são bloqueadas.
- Apenas pacotes com data futura e vagas disponíveis podem ser reservados.

Sua tarefa é implementar funcionalidades que demonstrem domínio técnico sobre os conceitos de delegates, Razor Pages e Entity Framework Core.

---

## Parte 1: Delegates e Events

### 1. Delegate para Cálculo de Descontos

- **Objetivo:** Utilizar delegate personalizado para encapsular lógica de negócio.
- Implemente um delegate chamado `CalculateDelegate` que encapsule uma lógica de negócio definida pelo professor. A função deverá receber um ou mais parâmetros e retornar um valor transformado, com base na necessidade do sistema definido.
- Para o caso do `PacoteTuristico`, aplicar um desconto de 10% no valor do Preço (que representa uma diária). Permita que o usuário informe um preço e veja o resultado.

### 2. Multicast Delegate para Registro de Logs

- **Objetivo:** Encadear múltiplas ações em um delegate.
- Implemente um delegate `Action<string>` com três métodos: `LogToConsole`, `LogToFile` e `LogToMemory`. Utilize o delegate para registrar operações do sistema (ex: criação de reserva).

### 3. Uso de Func com Expressão Lambda

- **Objetivo:** Aplicar `Func` com retorno de valor.
- Crie um `Func<int, int, decimal>` que calcule um valor.
- No caso do `PacoteTurismo`: O valor total de uma reserva com base no tamanho do pacote e valor do Preço (diária). Integre esse cálculo em uma página Razor.

### 4. Evento de Alerta para Limite de Capacidade

- **Objetivo:** Reagir a condições via evento personalizado.
- Implemente um evento `CapacityReached` na classe `[Entidade]`.
- No caso da agência de turismo, considere que a Entidade é `Reserva` e dispare o evento quando o número de reservas ultrapassar para um pacote de viagem e registre no console com um delegate.

---

## Parte 2: ASP.NET Razor Pages

### 5. Cadastro de Entidade com Validação

- **Objetivo 1:** Usar model binding com validação.
  Crie uma página Razor chamada `Create[Entidade].cshtml` que permita cadastrar uma entidade essencial ao sistema. O formulário deve conter pelo menos um campo de texto com validação de preenchimento obrigatório e comprimento mínimo. Use `ModelState.IsValid` para validar o envio dos dados e exiba mensagens de erro na própria página.
  No caso da agência de turismo, considere que a Entidade é `Reserva`.
- **Objetivo 2:** Usar model binding com validação.
  Implemente a página `Create[Entidade].cshtml`. Valide que o nome tem pelo menos 3 caracteres.
  No caso da agência de turismo, considere que a Entidade é `PacoteTuristico`.

### 6. Cadastro de Entidade com Objeto Complexo

- **Objetivo:** Encapsular dados em objetos e usar data annotations.
- Crie uma página `Create[Entidade].cshtml` que permita o cadastro de uma entidade composta por pelo menos dois campos definidos no escopo do sistema. Implemente as validações necessárias usando atributos como `[Required]`, `[MinLength]` ou `[StringLength]`, conforme o significado de cada campo no domínio da aplicação.

### 7. Detalhamento via Roteamento na URL

- **Objetivo:** Usar parâmetros de rota em Razor Pages.
- Crie uma página `[Entidade]Details.cshtml` que receba um identificador da entidade via rota (ex: `/[Entidade]Details/123`) e exiba os dados completos da instância correspondente. O campo usado como identificador e os dados exibidos devem ser definidos conforme as regras do sistema.

### 8. Sistema de Notas com Leitura e Escrita de Arquivos

- **Objetivo 1:** Implementar funcionalidades de entrada e saída de dados em arquivos.
  Crie uma página Razor chamada `ViewNotes.cshtml` que permita ao usuário criar uma anotação textual, salvando seu conteúdo como um arquivo `.txt` na pasta `wwwroot/files`. Após o envio, o sistema deve listar os arquivos disponíveis e permitir a visualização do conteúdo de cada um deles. Utilize `System.IO` para manipulação de arquivos e garanta a exibição segura do conteúdo na interface web.
- **Objetivo 2:** Implementar funcionalidade de leitura de arquivos.
  Implemente uma página `ViewNotes.cshtml` que leia arquivos `.txt` da pasta `wwwroot/files` e exiba o conteúdo selecionado.

---

## Parte 3: Acesso a Dados com EF Core

### 9. Criação de DbContext

- Implemente a classe `[NOME_DO_PROJETO]Context`, incluindo `DbSet` para todas as entidades que compõem o domínio do sistema. Registre o contexto no `Program.cs` e configure a conexão com um banco de dados relacional conforme especificado. Caso o professor não indique um banco, o aluno poderá escolher um compatível com EF Core.
- **Objetivo:** Definir e configurar um contexto de banco de dados com EF Core.

### 10. Modelagem e Relacionamento entre Entidades

- Implemente as entidades do sistema de acordo com o problema proposto pelo professor. Defina os relacionamentos entre elas (por exemplo: um para muitos, muitos para muitos, etc.) utilizando Fluent API ou DataAnnotations. Certifique-se de representar corretamente as propriedades de navegação e as chaves estrangeiras em cada entidade.
- **Objetivo:** Modelar o domínio do problema e estabelecer relacionamentos entre entidades usando EF Core.

---

## Parte 4: Scaffolding + Autenticação (Novas Competências)

### 11. Operações CRUD com Scaffolding e Personalização

- **Objetivo:** Gerar e adaptar páginas CRUD de acordo com o modelo.
1. Use o Visual Studio para gerar as páginas CRUD (Create, Read, Update, Delete) de uma das entidades principais do sistema, utilizando scaffolding. Certifique-se de que o `DbContext` esteja corretamente configurado e associado ao projeto.
2. Personalize as views geradas pelo scaffolding para refletir melhor o funcionamento e os dados do sistema modelado. Isso pode incluir exibição de dados relacionados (por exemplo: nomes de entidades associadas), formatação de valores (como moeda ou data) e ajustes visuais para tornar a interface mais amigável.

### 12. Exclusão Lógica e Autenticação

- **Objetivo:** Implementar controle de acesso e lógica de exclusão não destrutiva.
1. Altere a operação de deleção de uma das entidades principais do sistema para que ela utilize exclusão lógica. Em vez de remover o registro do banco, adicione um campo como `DeletedAt` ou `IsDeleted` e registre a remoção sem perder os dados.
2. Implemente um sistema de autenticação simples baseado em login e senha definidos no código (sem base de dados). Proteja as páginas sensíveis usando o atributo `[Authorize]` e configure os middlewares de autenticação e autorização no `Program.cs` ou `Startup.cs`.
