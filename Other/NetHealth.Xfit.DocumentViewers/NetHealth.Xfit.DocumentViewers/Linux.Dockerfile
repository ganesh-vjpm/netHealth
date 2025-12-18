FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine-amd64 AS base
WORKDIR /app
EXPOSE 8080 443
RUN apk add --no-cache icu-libs
RUN apk add --no-cache tzdata
FROM base AS final
COPY . .
#give app user permissions to workdir
RUN chown -R app /app
# apt update and install fonts
RUN apk update && \
    apk --no-cache add msttcorefonts-installer fontconfig && \
    # clear cache
    update-ms-fonts && \
    # update font cache
    fc-cache -f -v

# Enable the New Relic agent with log forwarding
# Requires NewRelic.Agent nuget package installed to your startup project
ENV CORECLR_ENABLE_PROFILING=1 \
CORECLR_PROFILER={36032161-FFC0-4B61-B559-F6C5D41BAE5A} \
CORECLR_NEWRELIC_HOME=/app/newrelic \
CORECLR_PROFILER_PATH=/app/newrelic/libNewRelicProfiler.so \
NEW_RELIC_APPLICATION_LOGGING_ENABLED=true \
NEW_RELIC_APPLICATION_LOGGING_FORWARDING_ENABLED=true \
NEW_RELIC_APPLICATION_LOGGING_FORWARDING_MAX_SAMPLES_STORED=10000 \
NEW_RELIC_APPLICATION_LOGGING_LOCAL_DECORATING_ENABLED=false
#overriding the default port from 8080 to 80
# Generic Ihost variable
ENV ASPNETCORE_HTTP_PORTS=8080
# Iwebhost variable
ENV ASPNETCORE_Urls=http://*:8080

#set app as user (app is default in .net 8)
USER app
#set time zone to Pittsburgh
ENV TZ="America/New_York"
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false
HEALTHCHECK CMD curl --fail http://localhost:8080/api/HealthCheck/Ping || exit 1
ENTRYPOINT ["dotnet", "NetHealth.Xfit.DocumentViewers.dll"]