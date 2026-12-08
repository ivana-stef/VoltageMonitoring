FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY VoltageMonitoringData/VoltageMonitoringData.csproj VoltageMonitoringData/
COPY VoltageMonitoringImporter/VoltageMonitoringImporter.csproj VoltageMonitoringImporter/
RUN dotnet restore VoltageMonitoringImporter/VoltageMonitoringImporter.csproj

COPY VoltageMonitoringData/ VoltageMonitoringData/
COPY VoltageMonitoringImporter/ VoltageMonitoringImporter/
RUN dotnet publish VoltageMonitoringImporter/VoltageMonitoringImporter.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
ENTRYPOINT ["dotnet", "VoltageMonitoringImporter.dll"]
