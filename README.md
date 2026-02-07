# BookManager

Aplicação ASP.NET Core (.NET 8) que expõe uma API REST simples para gerenciar um catálogo de livros em memória.

Resumo
- Endpoints para criar, listar, consultar, atualizar e excluir livros.
- Persistência em memória usando `DB.BooksDb` — dados são perdidos ao reiniciar a aplicação.
- Enum `Genre` serializado como string (configurado em `Program.cs`).
- Swagger disponível em ambiente de desenvolvimento.

Pré-requisitos
- Git instalado: https://git-scm.com/
- .NET 8 SDK: https://dotnet.microsoft.com/
- Visual Studio 2026 (opcional) ou outro editor/terminal com suporte a .NET

Clonar o repositório (passo obrigatório antes de rodar)
1. Abra um terminal.
2. Clone o repositório (substitua `<repo-url>` pelo URL do GitHub do projeto):
3. Entre na pasta do projeto:

Como executar (CLI)
1. Restaure dependências e compile:
2. Execute:
3. O terminal irá exibir a(s) URL(s) em que a API está disponível (por exemplo `https://localhost:5001`). Use essa URL para as requisições.

Como executar (Visual Studio 2026)
1. Abra a solução no Visual Studio.
2. Inicie o debug/executação usando __F5__ ou __Debug > Start Debugging__.
3. Swagger UI estará disponível em `https://localhost:{PORT}/swagger` (ambiente Development).

Endpoints principais
- Criar livro
  - `POST /api/books/create`
  - Body (JSON):
    ```json
    {
      "title": "Clean Code",
      "author": "Robert C. Martin",
      "price": 39.9,
      "stock": 10,
      "bookGenre": "Programming"
    }
    ```
  - Respostas:
    - `201 Created` — livro criado (retorna o objeto criado)
    - `400 Bad Request` — validação falhou
    - `409 Conflict` — já existe um livro com o mesmo título

- Listar todos os livros
  - `GET /api/books`
  - `200 OK` — retorna lista
  - `404 Not Found` — sem livros cadastrados

- Obter livro por id
  - `GET /api/books/{id}`
  - `200 OK` — retorna o livro
  - `404 Not Found` — não encontrado

- Atualizar livro por id
  - `PUT /api/books/{id}`
  - Body: mesmo formato de criação
  - `200 OK` (implementação atual) ou `404 Not Found`

- Excluir livro por id
  - `DELETE /api/books/{id}`
  - `200 OK` (implementação atual) ou `404 Not Found`

Exemplos (curl)
- Criar:
# Response
```json
{
  "id": 1,
  "title": "Clean Code",
  "author": "Robert C. Martin",
  "price": 39.9,
  "stock": 10,
  "bookGenre": "Programming"
}
```

- Listar:
```
curl -X GET https://localhost:5001/api/books
```


# Response
```json
{
  "books": [
    {
      "id": 1,
      "title": "Clean Code",
      "author": "Robert C. Martin",
      "price": 39.9,
      "stock": 10,
      "bookGenre": "Programming"
    }
  ]
}
```

- Obter por id:
```
curl -X GET https://localhost:5001/api/books/1
```

# Response
```json
{
  "id": 1,
  "title": "Clean Code",
  "author": "Robert C. Martin",
  "price": 39.9,
  "stock": 10,
  "bookGenre": "Programming"
}
```

- Atualizar:
```
curl -X PUT https://localhost:5001/api/books/1 -H "Content-Type: application/json" -d "{\"title\":\"Clean Code\",\"author\":\"Robert C. Martin\",\"price\":33.9,\"stock\":8,\"bookGenre\":\"Programming\"}"
```

# Response
```json
{
  "id": 1,
  "title": "Clean Code",
  "author": "Robert C. Martin",
  "price": 33.9,
  "stock": 8,
  "bookGenre": "Programming"
}
```

- Excluir:
```
curl -X DELETE https://localhost:5001/api/books/1
```

# Response
``
Operation completed in 97 ms

Validações importantes
- `Title` e `Author` em `BookRequestType`: `StringLength(120, MinimumLength = 2)`
- `Price`: `Range(0.1, 300)`
- `Stock`: `Range(1, 10000)`
- `BookGenre` é um enum (`Genre`) serializado como string

Observações
- A persistência é em memória: `DB.BooksDb`. Para produção, substitua por um repositório com EF Core ou outro banco.
- Verifique `Program.cs` para configurações de serialização e Swagger.
- Se quiser, posso:
  - adicionar um `dockerfile` e instruções de containerização;
  - gerar collection do Postman;
  - adaptar o README para CI/CD ou deploy em Azure/AWS.