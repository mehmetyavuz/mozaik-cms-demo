# Tek imaj: API + üç ön yüz. Hepsi aynı adresten sunulur.
#   /         ziyaretçi sitesi
#   /panel/   site yönetim paneli
#   /yonetim/ genel yönetim paneli
#   /api/     REST API (Swagger: /api/swagger)

# ---- Ön yüzler ---------------------------------------------------------------
FROM node:20-alpine AS web
WORKDIR /src

# Bağımlılıklar kaynak koddan önce kopyalanır; böylece yalnızca kod değiştiğinde yeniden kurulmaz.
COPY web/site/package.json web/site/package-lock.json web/site/
COPY web/panel/package.json web/panel/package-lock.json web/panel/
COPY web/yonetim/package.json web/yonetim/package-lock.json web/yonetim/
RUN cd web/site && npm ci --no-audit --no-fund \
 && cd ../panel && npm ci --no-audit --no-fund \
 && cd ../yonetim && npm ci --no-audit --no-fund

COPY web/ web/
RUN cd web/site && npx vite build --mode demo \
 && cd ../panel && npx vite build \
 && cd ../yonetim && npx vite build

# ---- API ---------------------------------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS api
WORKDIR /src
COPY api/ .
RUN dotnet publish WebApi/WebApi.csproj -c Release -o /out

# ---- Çalışma imajı -----------------------------------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=api /out .
COPY --from=web /src/web/site/dist wwwroot/
COPY --from=web /src/web/panel/dist wwwroot/panel/
COPY --from=web /src/web/yonetim/dist wwwroot/yonetim/

# Veritabanı ve yüklenen dosyalar konteynerin geçici diskinde durur: yeniden başlatma demoyu sıfırlar.
ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_HTTP_PORTS=8080 \
    Storage__DataDir=/data
RUN mkdir /data && chown app /data
USER app

EXPOSE 8080
ENTRYPOINT ["dotnet", "WebApi.dll"]
