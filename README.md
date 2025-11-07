PlataformaCursos API 
Este é um projeto de API RESTful para um sistema de plataforma de cursos, desenvolvido em C#.

O objetivo principal deste repositório é demonstrar a implementação de conceitos avançados de arquitetura de software, incluindo Clean Architecture (Arquitetura Limpa), Domain-Driven Design (DDD) e o padrão CQRS (Command Query Responsibility Segregation).

 Arquitetura e Conceitos Aplicados
Este projeto não é um CRUD comum. A sua estrutura foi desenhada para ser escalável, testável e de fácil manutenção, seguindo os princípios da Clean Architecture.

1. Clean Architecture (Arquitetura Limpa)
A solução é dividida em quatro projetos, cada um com uma responsabilidade clara. A "Regra da Dependência" é estritamente seguida: todas as dependências apontam para "dentro", em direção ao Domain.

Domain (Domínio): É o cérebro do sistema. Contém as entidades de negócio (ex: Curso.cs) e a lógica de negócio pura (ex: curso.Publicar()). Não depende de nenhum outro projeto.

Application (Aplicação): É o orquestrador. Contém os use cases (casos de uso) do sistema, implementados via CQRS. Define as interfaces (IAppDbContext) que a camada de Infrastructure deve implementar.

Infrastructure (Infraestrutura): É a camada técnica. Implementa as interfaces da Application. É aqui que reside o acesso ao banco de dados (Entity Framework Core, AppDbContext) e outras ferramentas externas.

WebAPI (Apresentação): É a porta de entrada. Recebe as requisições HTTP e as "despacha" para a camada de Application (via MediatR).

2. Domain-Driven Design (DDD)
A lógica de negócio está encapsulada dentro das entidades de domínio (Domain). Em vez de classes "anêmicas" (só com get/set), temos classes ricas com comportamento.

Exemplo: A classe Curso possui private set em suas propriedades e métodos de negócio como AlterarPreco(), que validam as regras antes de modificar o estado.

3. CQRS (Command Query Responsibility Segregation)
Separamos a lógica de "Escrita" (Comandos) da lógica de "Leitura" (Consultas).

Commands (Comandos): Alteram o estado do sistema (Create, Update, Delete). Eles passam pela lógica do Domain para garantir as regras de negócio.

Queries (Consultas): Apenas leem dados (GetById, GetAll). Elas podem consultar o banco diretamente para maior performance, retornando DTOs.

Usamos a biblioteca MediatR para implementar este padrão de forma limpa, desacoplando os Controllers dos Handlers.

Fluxo de uma Requisição (Ex: Criar Curso)
O diagrama abaixo mostra como uma requisição flui pela arquitetura:

[ Usuário (Swagger) ]
       ↓
[ 1. WebAPI (CursosController) ]
       ↓
[ 2. MediatR (Send Command) ]
       ↓
[ 3. Application (CreateCursoCommandHandler) ]
       ↓
[ 4. Domain (new Curso(...)) ]  <- Validação das regras de negócio
       ↓
[ 5. Application (IAppDbContext) ]
       ↓
[ 6. Infrastructure (AppDbContext.SaveChanges()) ]
       ↓
[ 7. Banco de Dados (SQLite) ]

 Tecnologias Utilizadas
.NET 8 (ou a versão que você usou)

ASP.NET Core Web API

C#

Entity Framework Core 8 (para acesso a dados)

SQLite (como banco de dados)

MediatR (para implementação do padrão CQRS/Mediator)

Swagger/OpenAPI (para documentação e teste da API)

 Como Executar o Projeto
Pré-requisitos
.NET 8 SDK

Visual Studio 2022

Passos
Clone este repositório:
git clone https://github.com/SEU-USUARIO/PlataformaCursos.git
Abra o arquivo PlataformaCursos.sln no Visual Studio 2022.

No Visual Studio, vá em Exibir -> Outras Janelas -> Console do Gerenciador de Pacotes.

No Console, certifique-se de que o "Projeto padrão" seja PlataformaCursos.Infrastructure e execute o comando para criar o banco de dados:
Update-Database

Defina o projeto PlataformaCursos.WebAPI como projeto de inicialização (clique com o botão direito nele > "Definir como Projeto de Inicialização").

Pressione F5 para rodar o projeto.

O Visual Studio abrirá o Swagger no seu navegador, pronto para testar os endpoints.

 Endpoints da API
O projeto implementa um CRUD completo para a entidade Curso:
Verbo	Rota	Descrição
POST	/api/cursos	Cria um novo curso.
GET	/api/cursos	Lista todos os cursos.
GET	/api/cursos/{id}	Obtém um curso específico pelo seu ID.
PUT	/api/cursos/{id}	Atualiza um curso existente.
DELETE	/api/cursos/{id}	Deleta um curso.