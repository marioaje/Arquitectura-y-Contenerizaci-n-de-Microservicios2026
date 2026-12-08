
# ETAPA 1: COMPILACION
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY APIBAnco.csproj ./

RUN dotnet restore APIBAnco.csproj

COPY . .

RUN dotnet publish "APIBAnco.csproj" \
		-c Release \
		-o /app/publish \ 
		--no-restore  \
		-p:DebugType=None \
		-p:DebugSymbols=false

RUN rm -f /app/publish/appsettings.Development.json \ 
	/app/publish/web.config


# ETAPA 2: EJECUCION
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

USER app

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "APIBAnco.dll"]
