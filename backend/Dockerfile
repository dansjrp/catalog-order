FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src
COPY ["src/CatalogOrder.Api/CatalogOrder.Api.csproj", "src/CatalogOrder.Api/"]
COPY ["src/CatalogOrder.Application/CatalogOrder.Application.csproj", "src/CatalogOrder.Application/"]
COPY ["src/CatalogOrder.Domain/CatalogOrder.Domain.csproj", "src/CatalogOrder.Domain/"]
COPY ["src/CatalogOrder.Infrastructure/CatalogOrder.Infrastructure.csproj", "src/CatalogOrder.Infrastructure/"]
RUN dotnet restore "src/CatalogOrder.Api/CatalogOrder.Api.csproj"
COPY . .
WORKDIR "/src/src/CatalogOrder.Api"
RUN dotnet build "CatalogOrder.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "CatalogOrder.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CatalogOrder.Api.dll"]
