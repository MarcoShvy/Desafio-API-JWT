#Desafio API JWT

API REST desenvolvida em .NET com foco em autenticação e autorização utilizando JWT, leitura e escrita de arquivos .txt com rotas protegidas.

##Objetivo

- Demonstrar a implementação de login, geração de token JWT e proteção de rotas autenticadas.

##Tecnologias

- .NET / ASP.NET Core

- C#

- JWT

- XUnit (testes)

##Funcionamento

O usuário informa login e senha.

A API valida as credenciais.

Um JWT é gerado e retornado.

Rotas protegidas exigem o token no header Authorization.

##Exemplo de uso

Login

POST /auth

{
  "username": "admin",
  "password": "teste01"
}

retorna token

POST /files/read com token bearer

{
    "path": "filepath.txt"
}

retorna conteúdo do arquivo

POST /files/write com token bearer

{
  "path": "filepath.txt",
  "content": "conteudo do arquivo a ser criado"
}


##Testes

Para executar os testes:

dotnet test