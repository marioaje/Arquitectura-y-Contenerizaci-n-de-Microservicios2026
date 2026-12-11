
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["NotificacionesWorker/NotificacionesWorker.csproj", "NotificacionesWorker/"]
COPY ["SharedContracts/SharedContracts.csproj", "SharedContracts/"]

RUN dotnet restore "NotificacionesWorker/NotificacionesWorker.csproj"

COPY . .

RUN dotnet publish "NotificacionesWorker/NotificacionesWorker.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore \
    -p:DebugType=None \
    -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

USER app

ENTRYPOINT ["dotnet", "NotificacionesWorker.dll"]
 
