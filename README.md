# 26-27-ASP.NET-CORE.MVC

# docker
docker compose up -d

# Correr a aplicação
dotnet run

dotnet watch run


## Migrações

# Instalar a ferramenta dotnet-ef (se necessário)
dotnet ef

# Se der erro "comando não encontrado":
dotnet tool install --global dotnet-ef

# Criar migrações
dotnet ef migrations add CriarTabelaEmployees
dotnet ef database update