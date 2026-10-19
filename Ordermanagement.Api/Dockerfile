FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Ordermanagement.Api/BabyShop.Api.csproj Ordermanagement.Api/
COPY Ordermanagement.Application/BabyShop.Application.csproj Ordermanagement.Application/
COPY Ordermanagement.CommonApi/BabyShop.CommonApi.csproj Ordermanagement.CommonApi/
COPY Ordermanagement.Domain/BabyShop.Domain.csproj Ordermanagement.Domain/
COPY Ordermanagement.Infrastructure/BabyShop.Infrastructure.csproj Ordermanagement.Infrastructure/

RUN dotnet restore Ordermanagement.Api/BabyShop.Api.csproj

COPY . .

RUN dotnet publish Ordermanagement.Api/BabyShop.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "BabyShop.Api.dll"]
