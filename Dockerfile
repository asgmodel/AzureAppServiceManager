FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["AzureAppServiceManager.csproj", "./"]
RUN dotnet restore "AzureAppServiceManager.csproj"
COPY . .
RUN dotnet publish "AzureAppServiceManager.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "AzureAppServiceManager.dll"]
