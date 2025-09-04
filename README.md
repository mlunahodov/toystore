# 🧸 ToyStore API

### **Integrantes do Grupo**
- **Matheus Oliveira de Luna** – RM555547  
- **Guilherme Guimarães** - RM557074
- **Celso Canaveze Teixeira Pinto** - RM556118
- ** Thiago Moreno Matheus** - RM554507

---

## 📌 Sobre o Projeto

O **ToyStore** é uma **API REST** desenvolvida em **C# com ASP.NET Core 8.0**, que gerencia um catálogo de brinquedos para crianças de até 14 anos.  

O sistema implementa operações completas de **CRUD** (Criar, Ler, Atualizar e Deletar), integra-se com **Oracle Database** usando **Entity Framework Core** e fornece documentação automática via **Swagger**.  

---

## 🗄️ Banco de Dados

> ⚡ **Observação Importante:**  
> O banco de dados **Oracle** já está **previamente populado** com **2 brinquedos iniciais** para facilitar os testes.  
> Assim, você pode testar diretamente os métodos **GET**, **PUT** e **DELETE** sem precisar criar novos registros.

---

## ✨ Funcionalidades

✅ **Listar brinquedos** cadastrados  
✅ **Buscar brinquedo específico** por ID  
✅ **Adicionar novos brinquedos**  
✅ **Atualizar brinquedos existentes**  
✅ **Excluir brinquedos** do catálogo  
✅ **Documentação automática via Swagger**  

---

## 🛠 Tecnologias Utilizadas

| Tecnologia | Finalidade |
|-----------|------------|
| **C#** | Linguagem principal do projeto |
| **.NET 8.0** | Framework para desenvolvimento da API |
| **ASP.NET Core Web API** | Estrutura base do projeto |
| **Entity Framework Core** | ORM para integração com o banco |
| **Oracle Database** | Persistência dos dados |
| **Swagger / Swashbuckle** | Documentação interativa da API |
| **Postman** | Testes dos endpoints |

---

## ⚙️ Configuração do Ambiente

### **Pré-requisitos**
- [Visual Studio 2022+](https://visualstudio.microsoft.com/)
- [.NET SDK 8.0+](https://dotnet.microsoft.com/download)
- Banco de Dados **Oracle** configurado
- [Postman](https://www.postman.com/) para testes

---

## 🚀 Como Executar o Projeto

### **1️⃣ Clonar o Repositório**
```bash
git clone https://github.com/mlunahodov/toystore
```

### **2️⃣ Acessar o Diretório**
```bash
cd toystore
```

### **3️⃣ Restaurar Pacotes**
```bash
dotnet restore
```

### **4️⃣ Rodar a Aplicação**
```bash
dotnet run
```

A API ficará disponível em:
```
http://localhost:5262/swagger
```

---

## 📂 Estrutura do Projeto

```
ToyStore/
├── Controllers/
│   └── BrinquedosController.cs    # Endpoints CRUD de brinquedos
├── Models/
│   └── Brinquedo.cs               # Modelo representando a tabela TDS_TB_Brinquedos
├── Data/
│   └── AppDbContext.cs            # Contexto do banco de dados
├── appsettings.json               # Configurações do banco Oracle
├── Program.cs                     # Configuração inicial da aplicação
├── ToyStore.csproj                # Configuração do projeto
└── ToyStore.sln                   # Solução do Visual Studio
```

---

## 🧩 Endpoints Disponíveis

| Método | Endpoint            | Descrição                   |
|--------|----------------------|-----------------------------|
| **GET** | `/api/brinquedos`     | Lista todos os brinquedos   |
| **GET** | `/api/brinquedos/{id}`| Retorna um brinquedo por ID |
| **POST**| `/api/brinquedos`     | Cria um novo brinquedo      |
| **PUT** | `/api/brinquedos/{id}`| Atualiza um brinquedo       |
| **DELETE** | `/api/brinquedos/{id}`| Remove um brinquedo        |

---

## 📌 Exemplos de JSON

### **POST** – Criar um Brinquedo
```json
{
    "id_brinquedo": 3,
    "nome_brinquedo": "Patinete Radical",
    "tipo_brinquedo": "Esporte",
    "classificacao": "10+",
    "tamanho": "Grande",
    "preco": 450.00
}
```

### **PUT** – Atualiza um Brinquedo
```json
{
    "id_brinquedo": 1,
    "nome_brinquedo": "Carrinho Turbo",
    "tipo_brinquedo": "Veículo",
    "classificacao": "3+",
    "tamanho": "Médio",
    "preco": 100.0
}
```

---

## 🧪 Testes via Swagger e Postman

A documentação interativa da API pode ser acessada via **Swagger**:

```
http://localhost:5262/swagger/index.html
```

---

### **📷 GET - Listar Brinquedos**
**Postman**  
![GET Postman](prints/postman_get.png)

**Swagger**  
![GET Swagger](prints/swagger_get.png)

---

### **📷 GET - Buscar Brinquedo por ID**
**Postman**  
![GET ID Postman](prints/postman_get_id.png)

**Swagger**  
![GET ID Swagger](prints/swagger_get_id.png)

---

### **📷 POST - Criar Brinquedo**
**Postman**  
![POST Postman](prints/postman_post.png)

**Swagger**  
![POST Swagger](prints/swagger_post.png)

---

### **📷 PUT - Atualizar Brinquedo**
**Postman**  
![PUT Postman](prints/postman_put.png)

**Swagger**  
![PUT Swagger](prints/swagger_put.png)

---

### **📷 DELETE - Remover Brinquedo**
**Postman**  
![DELETE Postman](prints/postman_delete.png)

**Swagger**  
![DELETE Swagger](prints/swagger_delete.png)

---
