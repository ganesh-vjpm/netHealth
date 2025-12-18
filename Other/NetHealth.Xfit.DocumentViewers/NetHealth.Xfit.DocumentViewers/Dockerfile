FROM mcr.microsoft.com/dotnet/aspnet:6.0-nanoserver-1809 AS base
WORKDIR /app
EXPOSE 80

FROM base AS final
COPY /publish .

HEALTHCHECK CMD curl --fail http://localhost:80/api/HealthCheck/Ping || exit 1
ENTRYPOINT ["dotnet", "NetHealth.Xfit.DocumentViewers.dll"]