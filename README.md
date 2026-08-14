# 📅 AgendamentosCrud

Sistema web desenvolvido para gerenciamento de **agendamentos de consultas**, permitindo cadastrar, visualizar, editar e excluir agendamentos.

O projeto foi desenvolvido utilizando **Visual Studio**, **ASP.NET Core MVC**, **Entity Framework Core** e **Migrations** para criação e gerenciamento do banco de dados.

---

## 🚀 Funcionalidades

O sistema possui as principais operações de um CRUD:

* ✅ Cadastrar novos agendamentos
* 📋 Listar agendamentos cadastrados
* ✏️ Editar agendamentos
* 🔎 Visualizar detalhes de um agendamento
* 🗑️ Excluir agendamentos
* 🗄️ Persistência dos dados utilizando Entity Framework Core
* 🔄 Controle da estrutura do banco através de Migrations

---

## 🛠️ Tecnologias utilizadas

* **C#**
* **ASP.NET Core MVC**
* **Entity Framework Core**
* **SQL Server**
* **Visual Studio**
* **Razor**
* **HTML5**
* **CSS3**
* **Entity Framework Core Migrations**

---

## 🗃️ Modelo de dados

O sistema utiliza uma entidade de **Agendamento**, responsável por armazenar as informações das consultas.

Exemplo:

```csharp
public class Agendamento
{
    public int Id { get; set; }

    public string Servico { get; set; }

    public DateTime Data { get; set; }

    public string Cliente { get; set; }
}
```

Os campos podem ser adaptados conforme a necessidade do projeto.

### Campos

| Campo     | Tipo       | Descrição                          |
| --------- | ---------- | ---------------------------------- |
| `Id`      | `int`      | Identificador único do agendamento |
| `Servico` | `string`   | Serviço ou tipo de consulta        |
| `Data`    | `DateTime` | Data do agendamento                |
| `Cliente` | `string`   | Nome do cliente/paciente           |

---

## 🗄️ Entity Framework Core

O projeto utiliza o **Entity Framework Core** para realizar a comunicação entre a aplicação e o banco de dados.

O `DbContext` é responsável por representar o banco de dados dentro da aplicação.

Exemplo:

```csharp
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Agendamento> Agendamentos { get; set; }
}
```

---

## 🔄 Migrations

As **Migrations do Entity Framework Core** são utilizadas para criar e atualizar a estrutura do banco de dados a partir dos modelos definidos na aplicação.

### Criar uma Migration

No **Package Manager Console** do Visual Studio:

```powershell
Add-Migration InitialCreate
```

Ou utilizando o .NET CLI:

```bash
dotnet ef migrations add InitialCreate
```

### Aplicar a Migration

No Package Manager Console:

```powershell
Update-Database
```

Ou utilizando o CLI:

```bash
dotnet ef database update
```

Após executar o comando, o Entity Framework Core criará ou atualizará o banco de dados de acordo com a Migration.

---

## ⚙️ Configuração do banco de dados

A conexão com o SQL Server é configurada normalmente no arquivo:

```text
appsettings.json
```

Exemplo:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=AgendamentosCrud;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

A string de conexão pode ser alterada de acordo com a configuração do SQL Server utilizado.

---

## ▶️ Como executar o projeto

### 1. Clonar o projeto

```bash
git clone URL_DO_REPOSITORIO
```

Entre na pasta:

```bash
cd AgendamentosCrud
```

### 2. Abrir no Visual Studio

Abra o arquivo:

```text
AgendamentosCrud.sln
```

ou o arquivo `.csproj` diretamente no Visual Studio.

### 3. Restaurar os pacotes

No terminal:

```bash
dotnet restore
```

### 4. Criar/aplicar o banco

Execute:

```bash
dotnet ef database update
```

Caso ainda não exista uma Migration:

```bash
dotnet ef migrations add InitialCreate
```

e depois:

```bash
dotnet ef database update
```

### 5. Executar

No Visual Studio, pressione:

```text
F5
```

ou utilize:

```text
Ctrl + F5
```

Também é possível executar pelo terminal:

```bash
dotnet run
```

---

## 🧩 CRUD

O sistema segue o padrão CRUD:

### Create

Permite cadastrar um novo agendamento.

### Read

Exibe a lista de agendamentos e os detalhes de cada registro.

### Update

Permite alterar os dados de um agendamento existente.

### Delete

Permite excluir um agendamento cadastrado.

---

## 🎨 Interface

A interface foi desenvolvida utilizando **Razor, HTML e CSS**, com uma tabela para apresentação dos agendamentos e opções de:

```text
Edit | Details | Delete
```

Também existe uma opção para criação de novos registros:

```text
Create New
```

O layout utiliza uma aparência simples e responsiva, facilitando o uso em diferentes tamanhos de tela.

---

## 🖥️ Exemplo da aplicação

A tela principal apresenta os agendamentos cadastrados:

```text
--------------------------------------------------------------
                 Lista de agendamentos
--------------------------------------------------------------

Create New

Serviço                 Data                         Ações
--------------------------------------------------------------
Limpeza de pele         25/10/2026                  Edit | Details | Delete
Hidratação profunda     12/09/2026                  Edit | Details | Delete
--------------------------------------------------------------
```

---

## 📌 Objetivo do projeto

O objetivo deste projeto é demonstrar a implementação de um sistema CRUD utilizando **ASP.NET Core MVC**, aplicando conceitos de:

* Desenvolvimento web com C#
* Arquitetura MVC
* Entity Framework Core
* Banco de dados relacional
* Migrations
* Operações CRUD
* Razor Views
* Model Binding
* Controllers
* Persistência de dados

---

## 👨‍💻 Desenvolvimento

Projeto desenvolvido para fins de estudo e prática de desenvolvimento de aplicações web utilizando **C# e ASP.NET Core MVC**.

---

## Desenvolvido por:

**Ana Carolline Garcez**

## 📄 Licença

Este projeto pode ser utilizado para fins educacionais e de estudo.
