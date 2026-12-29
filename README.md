# Locadora de Veículos — ASP.NET WebForms (C#)

Sistema web de **locação de veículos** desenvolvido em **2012** como trabalho acadêmico do curso de **Ciência da Computação (Unifeso)**. Foi um dos meus primeiros sistemas completos em **C#**, e está publicado aqui como registro da minha trajetória com a plataforma .NET.

> O projeto começou com a ideia de ser um sistema de **rastreamento de veículos**, por isso a solução e o namespace se chamavam `Rastreamento`. Com o prazo da disciplina e o conhecimento que eu tinha na época, reduzi o escopo para a gestão da locação, que dava para entregar completa. Os nomes foram trocados para `Locadora` para refletir o que o sistema realmente faz; o restante do código foi mantido como estava.

## Funcionalidades

- **Login** de usuários e **administração de usuários** (cadastro, alteração de senha e exclusão)
- **Clientes**: cadastro, alteração, exclusão e pesquisa por CPF, nome, RG ou telefone
- **Veículos**: cadastro, alteração e exclusão, com marca (tabela própria), modelo, ano, fabricação e motor
  - pesquisa por **marca**, **placa** e **modelo**
  - listagem de veículos **disponíveis**, **alugados** e com **devolução vencida**
- **Locação**: seleção do cliente, pesquisa e seleção do veículo, datas de locação e devolução
- **Relatório** de clientes

## Tecnologias

- C# / .NET Framework 4.8 (originalmente 4.0)
- ASP.NET WebForms (páginas `.aspx` com code-behind, Master Page, controles DataGrid)
- ADO.NET com OleDb
- Microsoft Access (`.mdb`)
- jQuery 1.4 e CSS

## Estrutura

```
Locadora.sln
Locadora/
├── Login.aspx          Autenticação
├── Menu.aspx           Menu principal (fundo-locadora.png: ilustração própria)
├── Home.aspx           Cadastro e pesquisa de veículos
├── Cliente.aspx        Cadastro e pesquisa de clientes
├── Locacao.aspx        Registro de locações
├── Relatorio.aspx      Relatório de clientes
├── AdminUsuarios.aspx  Gerenciamento de usuários
├── Conexao.cs          Caminho do banco de dados
├── BancoDeDados.cs     Cria o banco Access com dados fictícios na primeira execução
└── Site.Master         Layout base
database/schema.sql     Estrutura do banco e dados fictícios
PENDENCIAS.txt          Lista de melhorias anotadas na época
```

## Como executar

Requisitos: Windows e Visual Studio com a carga de trabalho **ASP.NET e desenvolvimento Web** (inclui o IIS Express e o .NET Framework 4.8).

1. Abra `Locadora.sln` no Visual Studio (pelo arquivo `.sln`, não pela opção "Abrir Pasta").
2. Pressione **F5**. O projeto roda no **IIS Express em 32 bits**, exigido pelo provedor Microsoft Jet OLEDB 4.0 do Access.
3. Na primeira execução, o sistema cria `App_Data/banco.mdb` com a estrutura e dados fictícios (classe `BancoDeDados`), sem precisar do Microsoft Access.
4. Acesse `/Login.aspx` e entre com o usuário fictício `ADMIN` / `admin`.

> O banco de dados original não foi publicado porque continha dados pessoais. O script `database/schema.sql` documenta a mesma estrutura criada automaticamente.

## O que eu faria diferente hoje

Este código representa o meu nível em 2012. Revisitando o projeto com a experiência atual, eu mudaria:

| Hoje no projeto | Como eu faria agora |
|---|---|
| SQL montado por concatenação de strings (vulnerável a **SQL injection**) | Consultas parametrizadas ou um ORM (**Entity Framework Core**) |
| Senhas armazenadas em texto puro | Hash com salt (PBKDF2/BCrypt) e ASP.NET Core Identity |
| Regras de negócio e acesso a dados no code-behind das páginas | Camadas separadas (domínio, aplicação, infraestrutura), injeção de dependências e **SOLID** |
| `try/catch` vazios que escondem erros | Tratamento de exceções e logging estruturado |
| Microsoft Access e WebForms | ASP.NET Core (MVC ou API + front-end), SQL Server/PostgreSQL |
| Sem testes | Testes unitários e de integração (xUnit) |

Versões modernas desses conceitos estão em outros repositórios, como o [TesteTecnicoAvanade](https://github.com/limongi1234/TesteTecnicoAvanade) (microsserviços em .NET 8 com RabbitMQ e JWT) e o [minimal-aps](https://github.com/limongi1234/minimal-aps) (Minimal APIs, JWT e testes).

## Autor

**Renato Lemos** · [LinkedIn](https://www.linkedin.com/in/renato-lemos-limongi/) · [GitHub](https://github.com/limongi1234)
