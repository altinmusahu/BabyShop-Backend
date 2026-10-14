FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Ordermanagement.Api/Ordermanagement.Api.csproj Ordermanagement.Api/
COPY Ordermanagement.Application/Ordermanagement.Application.csproj Ordermanagement.Application/
COPY Ordermanagement.CommonApi/Ordermanagement.CommonApi.csproj Ordermanagement.CommonApi/
COPY Ordermanagement.Domain/Ordermanagement.Domain.csproj Ordermanagement.Domain/
COPY Ordermanagement.Infrastructure/Ordermanagement.Infrastructure.csproj Ordermanagement.Infrastructure/
COPY Ordermanagement.DatabaseMigration/Ordermanagement.DatabaseMigration.csproj Ordermanagement.DatabaseMigration/

RUN dotnet restore Ordermanagement.Api/Ordermanagement.Api.csproj

COPY . .

RUN dotnet publish Ordermanagement.Api/Ordermanagement.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Ordermanagement.Api.dll"]