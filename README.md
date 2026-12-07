# TestCSharp — Integração .NET & Oracle Database com Entity Framework Core

Projeto desenvolvido em **C# (.NET 11)** com foco na persistência de dados em **Oracle Database** utilizando **Entity Framework Core** na abordagem **Code-First**. A estrutura aplica mapeamento objeto-relacional (ORM) por meio de **Data Annotations**, controle de versões de esquema via **Migrations** e boas práticas de segurança para proteção de credenciais.

---

## Tecnologias Utilizadas

* **Linguagem & Runtime:** C# / .NET 11 (`net11.0`)
* **ORM:** Entity Framework Core (`Oracle.EntityFrameworkCore`)
* **Banco de Dados:** Oracle Database (Ambiente acadêmico FIAP)
* **Gerenciamento de Configurações:** `Microsoft.Extensions.Configuration.Json`
* **Controle de Versão:** Git & GitHub (Fluxo com branches `main` e `develop`)

---

## Arquitetura e Modelagem de Dados

O modelo relacional foi construído a partir das entidades C# utilizando **Data Annotations** (`[Table]`, `[Key]`, `[Column]`, `[Required]`, `[StringLength]`, `[ForeignKey]`):

| Entidade C# | Tabela Oracle | Descrição e Relacionamentos |
| :--- | :--- | :--- |
| `Produto` | `T_TESTE_PRODUTO` | Cadastro base de produtos com identificador, nome e preço. |
| `Categoria` | `T_TESTE_CATEGORIA` | Classificação de produtos com validação de obrigatoriedade e limite de caracteres. |
| `Cliente` | `T_TESTE_CLIENTE` | Registro de clientes com nome, e-mail obrigatório e telefone opcional. |
| `Pedido` | `T_TESTE_PEDIDO` | Registro de pedidos com data, valor total (`NUMBER(10,2)`) e chave estrangeira (`ID_CLIENTE`) vinculada a `T_TESTE_CLIENTE`. |

---

## Estrutura do Projeto

```text
TestCSharp/
├── .gitignore
├── README.md
└── TestCSharp/
    ├── Migrations/              # Histórico de evolução do esquema do banco Oracle
    ├── AppDbContext.cs          # Contexto do EF Core (DbSets e leitura da Connection String)
    ├── Categoria.cs             # Modelo T_TESTE_CATEGORIA
    ├── Cliente.cs               # Modelo T_TESTE_CLIENTE
    ├── Pedido.cs                # Modelo T_TESTE_PEDIDO (com ForeignKey)
    ├── Produto.cs               # Modelo T_TESTE_PRODUTO
    ├── Program.cs               # Ponto de entrada e testes de persistência
    ├── TestCSharp.csproj        # Dependências e configurações do projeto .NET 11
    └── appsettings.example.json # Modelo seguro da string de conexão
