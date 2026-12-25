FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS source
WORKDIR /src
COPY . .

# Only the files restore reads survive, so the restore layer below is rebuilt only when one of them changes.
FROM source AS manifests
RUN find . -type f ! -name '*.csproj' ! -name '*.props' ! -name '*.targets' ! -name global.json ! -iname nuget.config -delete \
    && find . -type d -empty -delete

FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG TARGETARCH
WORKDIR /src
COPY --from=manifests /src .
RUN dotnet restore Host/WorkHarbor.Host -a $TARGETARCH
COPY --from=source /src .
RUN dotnet publish Host/WorkHarbor.Host --configuration Release --no-restore -a $TARGETARCH --self-contained false \
    -p:UseAppHost=false --output /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "WorkHarbor.Host.dll"]
