FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Katman proje dosyalarını kopyala ve bağımlılıkları geri yükle
COPY KelimeAvcisi.slnx ./
COPY src/KelimeAvcisi.Entity/KelimeAvcisi.Entity.csproj src/KelimeAvcisi.Entity/
COPY src/KelimeAvcisi.DataAccess/KelimeAvcisi.DataAccess.csproj src/KelimeAvcisi.DataAccess/
COPY src/KelimeAvcisi.Business/KelimeAvcisi.Business.csproj src/KelimeAvcisi.Business/
COPY src/KelimeAvcisi.API/KelimeAvcisi.API.csproj src/KelimeAvcisi.API/

RUN dotnet restore src/KelimeAvcisi.API/KelimeAvcisi.API.csproj

# Tüm kaynak kodları kopyala ve Release olarak yayınla
COPY src/ src/
RUN dotnet publish src/KelimeAvcisi.API/KelimeAvcisi.API.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080

# Render dinamik PORT ortam değişkenini okur (yerelde yoksa 8080 kullanır)
ENTRYPOINT ["sh", "-c", "ASPNETCORE_URLS=http://0.0.0.0:${PORT:-8080} dotnet KelimeAvcisi.API.dll"]
