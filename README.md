# Livraria API

API REST simples para gerenciamento de livros em memória, desenvolvida em **ASP.NET Core**.

Ela permite:

- Cadastrar livros
- Listar todos os livros
- Buscar livro por ID
- Atualizar livro
- Deletar livro

Os dados são armazenados em uma lista estática em memória (não há banco de dados).

---

## Tecnologias utilizadas

- .NET **8** (ASP.NET Core Web API)
- Swagger (Swashbuckle) para documentação interativa
- System.Text.Json com `JsonStringEnumConverter` para serializar/enumerar enums como string

---

## Pré-requisitos

Para rodar o projeto, você precisa ter instalado:

- [.NET SDK](https://dotnet.microsoft.com/download) (versão 8.0 ou superior)
- Editor/IDE:  
  - Visual Studio Code  

---

## Como rodar o projeto

### Clonar o repositório

```bash
git clone <url-do-repositorio>
cd <pasta-do-projeto>
```

### 2. Restaurar dependências

```bash
dotnet restore
```

### 3. Rodar a API

```bash
dotnet run
```

### 4. Acessar Swagger

```bash
https://localhost:7042/swagger/index.html
```

---

## Configuração geral da API

- Base URL da API:
	- /api/books
- Todas as rotas estão no `BooksController`.
- Os enums (como `GenreEnum`) são serializados como string no JSON, graças à configuração:

```csharp
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
```

---

## Modelos

### Enum: GenreEnum

```csharp
public enum GenreEnum
{
    Romance,
    Ficcao,
    FiccaoCientifica,
    Fantasia,
    Mistério
}
```

- Enum: GenreEnum

```json
    "genre": "Romance"
```

### Entidade: Book

```csharp
public class Book
{
    public int Id { get; set; }

    [Required]
    [MinLength(2)]
    public string Title { get; set; }

    [Required]
    [MinLength(2)]
    public string Author { get; set; }

    public GenreEnum Genre { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int Stock { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; }
}
```

### DTO de entrada: BookRequest

```csharp
public class BookRequest
{
    [Required(ErrorMessage = "O campo {0} é obrigatorio")]
    public string Title { get; set; }

    [Required(ErrorMessage = "O campo {0} é obrigatorio")]
    public string Author { get; set; }

    [Required(ErrorMessage = "O campo {0} é obrigatorio")]
    public GenreEnum Genre { get; set; }

    [Required(ErrorMessage = "O campo {0} é obrigatorio")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "O campo {0} é obrigatorio")]
    public int Stock { get; set; }
}
```

- Esse é o objeto esperado no corpo (`body`) das requisições de Create e Update.

### Wrapper de retorno: ReturnResponse<T>

- Usado na maioria das rotas (exceto `GetAll` que retorna a lista direta).

```csharp
public class ReturnResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public T Data { get; set; }
}
```

- Exemplo de resposta:

```json
{
  "success": true,
  "message": "Livro cadastrado.",
  "data": {
    "id": 1,
    "title": "Dom Casmurro",
    "author": "Machado de Assis",
    "genre": "Romance",
    "price": 39.9,
    "stock": 10,
    "createdAt": "2026-01-22T16:00:00",
    "updatedAt": "0001-01-01T00:00:00"
  }
}
```

---

## Documentação das Rotas

### 1. Listar todos os livros

```http
GET /api/books
```

- Descrição
    
    - Retorna a lista de todos os livros cadastrados em memória.

- Resposta de sucesso – 200 OK

```json
[
  {
    "id": 1,
    "title": "Dom Casmurro",
    "author": "Machado de Assis",
    "genre": "Romance",
    "price": 39.9,
    "stock": 10,
    "createdAt": "2026-01-22T16:00:00",
    "updatedAt": "0001-01-01T00:00:00"
  }
]
```

- Observação: essa rota não usa `ReturnResponse<T>`, ela retorna diretamente `List<Book>`.

### 2. Buscar livro por ID

```http
GET /api/books/{id}
```

- Parâmetros de rota

    - `id` (int) – ID do livro

- Descrição
    
    - Busca um livro específico pelo ID.

- Resposta de sucesso – 200 OK

```json
{
  "success": true,
  "message": "Livro encontrado.",
  "data": {
    "id": 1,
    "title": "Dom Casmurro",
    "author": "Machado de Assis",
    "genre": "Romance",
    "price": 39.9,
    "stock": 10,
    "createdAt": "2026-01-22T16:00:00",
    "updatedAt": "0001-01-01T00:00:00"
  }
}
```

- Erro – 404 Not Found (livro não encontrado)

```json
{
  "success": false,
  "message": "Livro não encontrado.",
  "data": null
}
```

### 3. Cadastrar novo livro

```http
POST /api/books
Content-Type: application/json
```

- Body (BookRequest)

```json
{
  "title": "Dom Casmurro",
  "author": "Machado de Assis",
  "genre": "Romance",
  "price": 39.9,
  "stock": 10
}
```

- Descrição
    
    - Cria um novo livro na lista em memória.

- Validações realizadas:

    - Title obrigatório e não vazio

    - Author obrigatório e não vazio

    - Price ≥ 0

    - Stock ≥ 0

    - Genre deve ser um valor válido de GenreEnum

    - Não pode existir outro livro com mesmo título e autor

- Resposta de sucesso – 201 Created

```json
{
  "success": true,
  "message": "Livro cadastrado.",
  "data": {
    "id": 1,
    "title": "Dom Casmurro",
    "author": "Machado de Assis",
    "genre": "Romance",
    "price": 39.9,
    "stock": 10,
    "createdAt": "2026-01-22T16:00:00",
    "updatedAt": "0001-01-01T00:00:00"
  }
}
```

- Possíveis erros – 400 Bad Request

    - Requisição nula/inválida:

    ```json
    {
      "success": false,
      "message": "Requisição inválida.",
      "data": null
    }
    ```

    - Campo obrigatório faltando (exemplo título):

    ```json
    {
      "success": false,
      "message": "O título é obrigatório.",
      "data": null
    }
    ```

    - Gênero inválido:

    ```json
    {
      "success": false,
      "message": "O gênero informado é inválido.",
      "data": null
    }
    ```

- Erro 409 Conflict

    - Livro duplicado (mesmo título e autor):

    ```json
    {
      "success": false,
      "message": "Já existe um livro com este título e autor.",
      "data": null
    }
    ```

### 4. Atualizar livro existente

```http
PUT /api/books/{id}
Content-Type: application/json
```

- Parâmetros de rota

    - `id` (int) – ID do livro a ser atualizado

- Body (BookRequest)

```json
{
  "title": "Dom Casmurro (Edição Revisada)",
  "author": "Machado de Assis",
  "genre": "Romance",
  "price": 49.9,
  "stock": 5
}
```

- Descrição
    
    - Atualiza os dados de um livro existente.
    
    - O UpdatedAt é atualizado para DateTime.UtcNow.

- Validações são as mesmas do POST, com a diferença que::

    - Na checagem de livro duplicado, o próprio ID é ignorado:
    
    ```csharp
    bool bookExists = id != null
    ? _livros.Any(l =>
        l.Title.Equals(request.Title, StringComparison.OrdinalIgnoreCase) &&
        l.Author.Equals(request.Author, StringComparison.OrdinalIgnoreCase) &&
        l.Id != id)
    : ...
    ```

- Resposta de sucesso – 200 OK

```json
{
  "success": true,
  "message": "Livro atualizado.",
  "data": {
    "id": 1,
    "title": "Dom Casmurro (Edição Revisada)",
    "author": "Machado de Assis",
    "genre": "Romance",
    "price": 49.9,
    "stock": 5,
    "createdAt": "2026-01-22T16:00:00",
    "updatedAt": "2026-01-22T16:30:00Z"
  }
}
```

- Erros – 404 Not Found

    - Livro não encontrado:

    ```json
    {
      "success": false,
      "message": "Livro não encontrado.",
      "data": null
    }
    ```

- Possíveis erros – 400 Bad Request

    - Mesmos erros de validação do `POST` (campos obrigatórios, preço/estoque negativo, gênero inválido, livro duplicado, etc.).



### 5. Deletar livro

```http
DELETE /api/books/{id}
```

- Parâmetros de rota

    - `id` (int) – ID do livro a ser removido

- Descrição

    - Remove o livro da lista em memória.

- Resposta de sucesso – 204 NoContent

- Erro – 404 Not Found (livro não encontrado)

```json
{
  "success": false,
  "message": "Livro não encontrado.",
  "data": null
}
```

---

## Testando com exemplos (curl)

### Criar livro

```json
curl -X POST "https://localhost:7111/api/books" ^
  -H "Content-Type: application/json" ^
  -d "{
        \"title\": \"Dom Casmurro\",
        \"author\": \"Machado de Assis\",
        \"genre\": \"Romance\",
        \"price\": 39.9,
        \"stock\": 10
      }"
```

### Listar todos

```json
curl "https://localhost:7111/api/books"
```

### Buscar por ID

```json
curl "https://localhost:7111/api/books/1"
```

### Atualizar

```json
curl -X PUT "https://localhost:7111/api/books/1" ^
  -H "Content-Type: application/json" ^
  -d "{
        \"title\": \"Dom Casmurro (Edição Revisada)\",
        \"author\": \"Machado de Assis\",
        \"genre\": \"Romance\",
        \"price\": 49.9,
        \"stock\": 5
      }"
```

### Deletar

```json
curl -X DELETE "https://localhost:7111/api/books/1"
```

---

## Observações finais

- Os dados são mantidos apenas em memória enquanto a API estiver rodando.
- Ao reiniciar a aplicação, a lista `_livros` é recriada vazia.
- Esse projeto é ideal para estudo de:
    - ASP.NET Core Web API
    - Rotas REST
    - Validação manual + DataAnnotations
    - Enum como string no JSON