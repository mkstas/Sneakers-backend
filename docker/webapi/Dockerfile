FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build

WORKDIR /src

COPY Directory.Build.props Directory.Packages.props src/Sneakers.slnx ./
COPY src/Core/Domain/Domain.csproj src/Core/Domain/
COPY src/Core/Application/Application.csproj src/Core/Application/
COPY src/Infrastructure/Persistence/Persistence.csproj src/Infrastructure/Persistence/
COPY src/Infrastructure/CacheService/CacheService.csproj src/Infrastructure/CacheService/
COPY src/Presentation/Contracts/Contracts.csproj src/Presentation/Contracts/
COPY src/Presentation/WebApi/WebApi.csproj src/Presentation/WebApi/

RUN dotnet restore src/Presentation/WebApi/WebApi.csproj

COPY src/ ./src/

RUN dotnet publish src/Presentation/WebApi/WebApi.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS final

WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "WebApi.dll"]
