
# ETAPA 1: COMPILACION
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY APIBanco.csproj ./

RUN dotnet restore APIBanco.csproj

COPY . .

RUN dotnet publish APIBanco.csproj -c Release -o /app/publish --no-restore

# ETAPA 2: EJECUCION
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

USER app

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "APIBanco.dll"]
