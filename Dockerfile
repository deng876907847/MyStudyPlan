# 构建 IoTIngestApi 的多阶段 Dockerfile（支持非 root 运行）
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ApiSamples/IoTIngestApi/IoTIngestApi.csproj ApiSamples/IoTIngestApi/
RUN dotnet restore ApiSamples/IoTIngestApi/IoTIngestApi.csproj
COPY . .
RUN dotnet publish ApiSamples/IoTIngestApi/IoTIngestApi.csproj -c Release -o /app/out /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
# 非 root 用户
RUN adduser --disabled-password --gecos "" app && \
    mkdir -p /app /tmp/dumps && chown -R app:app /app /tmp/dumps
USER app
WORKDIR /app
COPY --from=build /app/out ./
ENV ASPNETCORE_URLS=http://0.0.0.0:8080 \
    DOTNET_gcServer=1 \
    DOTNET_DbgEnableMiniDump=1 \
    DOTNET_DbgMiniDumpType=2 \
    DOTNET_DbgMiniDumpName=/tmp/dumps/iot_ingest_%e_%p_%t.dmp
EXPOSE 8080
ENTRYPOINT ["dotnet", "IoTIngestApi.dll"]