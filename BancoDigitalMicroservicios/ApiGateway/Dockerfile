
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["ApiGateway/ApiGateway.csproj", "ApiGateway/"]
COPY ["SharedContracts/SharedContracts.csproj", "SharedContracts/"]

RUN dotnet restore "ApiGateway/ApiGateway.csproj"

COPY . .

RUN dotnet publish "ApiGateway/ApiGateway.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore \
    -p:DebugType=None \
    -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

USER app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "ApiGateway.dll"]
 
