# Estágio de Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copiar os csproj (melhora cache)
COPY src/StarReport/StarReport.Api/StarReport.Api.csproj StarReport.Api/
COPY src/StarReport/StarReport.Shared/StarReport.Shared.csproj StarReport.Shared/

RUN dotnet restore StarReport.Api/StarReport.Api.csproj

# Copiar tudo
COPY src/StarReport/ .

# Build
WORKDIR /src/StarReport.Api
RUN dotnet build -c Release -o /app/build

# Publish
FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "StarReport.Api.dll"]
