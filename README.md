# dotnet-cep-api

Uma API simples em .NET 7 que recebe um CEP, consulta a API do ViaCEP e devolve os dados do endereco de forma organizada.

Esse projeto foi pensado para ser direto ao ponto, facil de entender e bom para estudo de:

- ASP.NET Core Web API
- Consumo de API externa com `HttpClient`
- Programacao assincrona com `async/await`
- Organizacao basica em `Controllers`, `Services` e `Models`
- Swagger para documentacao e testes

## O que a API faz

Voce envia um CEP para o endpoint:

```http
GET /cep/{cep}
```

A API consulta o ViaCEP em:

```text
https://viacep.com.br/ws/{cep}/json/
```

E retorna os dados do endereco.

Exemplo:

```http
GET /cep/01001000
```

Resposta esperada:

```json
{
  "cep": "01001-000",
  "logradouro": "Praça da Sé",
  "bairro": "Sé",
  "localidade": "São Paulo",
  "uf": "SP",
  "complemento": "lado ímpar"
}
```

Se o CEP for invalido ou nao for encontrado, a API retorna `404 Not Found`.

## Estrutura do projeto

O projeto foi organizado de forma simples:

```text
Controllers/
Models/
Services/
Program.cs
```

Resumo de cada parte:

- `Controllers`: recebe a requisicao HTTP e devolve a resposta
- `Services`: concentra a regra de consumo da API externa
- `Models`: representa os dados retornados pelo ViaCEP
- `Program.cs`: configuracao da aplicacao, `HttpClient` e Swagger

## Tecnologias usadas

- .NET 7
- ASP.NET Core Web API
- `HttpClient`
- Swagger / Swashbuckle

## Como rodar o projeto

### 1. Restaurar os pacotes

```powershell
dotnet restore
```

### 2. Executar a aplicacao

```powershell
dotnet run
```

### 3. Abrir o Swagger

Depois que a API iniciar, acesse no navegador:

```text
http://localhost:xxxx/swagger
```

Se preferir, voce tambem pode testar direto pelo endpoint:

```text
http://localhost:xxxx/cep/01001000
```

## Endpoint disponivel

### Buscar endereco por CEP

```http
GET /cep/{cep}
```

Exemplo:

```http
GET /cep/01001000
```

Resposta de sucesso:

```json
{
  "cep": "01001-000",
  "logradouro": "Praça da Sé",
  "bairro": "Sé",
  "localidade": "São Paulo",
  "uf": "SP",
  "complemento": "lado ímpar"
}
```

Resposta quando nao encontrar:

```json
{
  "message": "CEP invalido ou nao encontrado."
}
```

## Detalhes de implementacao

Alguns cuidados simples foram adicionados para deixar a API mais profissional:

- uso de `async/await`
- tratamento de erro com `try/catch`
- sanitizacao do CEP para aceitar apenas numeros
- retorno `404` para CEP invalido ou inexistente
- Swagger habilitado para documentacao e testes

## Observacao importante

O projeto esta em `.NET 7`, como solicitado. Hoje essa versao ja esta fora do periodo de suporte oficial da Microsoft, entao, para uso em producao, o ideal seria considerar uma versao suportada, como `.NET 8` ou superior.

## Ideias de proximos passos

Se quiser evoluir esse projeto depois, algumas boas melhorias seriam:

- adicionar testes automatizados
- validar CEP com `DataAnnotations` ou `FluentValidation`
- usar interface para o service
- adicionar logging
- mapear respostas de erro com mais detalhes

## Autor

Projeto criado como exemplo de uma Web API simples e organizada para consulta de CEP com ViaCEP.
