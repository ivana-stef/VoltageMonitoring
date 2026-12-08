FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY VoltageMonitoringData/VoltageMonitoringData.csproj VoltageMonitoringData/
COPY VoltageMonitoringApi/VoltageMonitoringApi.csproj VoltageMonitoringApi/
RUN dotnet restore VoltageMonitoringApi/VoltageMonitoringApi.csproj

COPY VoltageMonitoringData/ VoltageMonitoringData/
COPY VoltageMonitoringApi/ VoltageMonitoringApi/
RUN dotnet publish VoltageMonitoringApi/VoltageMonitoringApi.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "VoltageMonitoringApi.dll"]
