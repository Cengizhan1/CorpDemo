FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY NetStarter.Domain/NetStarter.Domain.csproj NetStarter.Domain/
COPY NetStarter.Application/NetStarter.Application.csproj NetStarter.Application/
COPY NetStarter.Infrastructure/NetStarter.Infrastructure.csproj NetStarter.Infrastructure/
COPY NetStarter.Api/NetStarter.Api.csproj NetStarter.Api/
RUN dotnet restore NetStarter.Api/NetStarter.Api.csproj

COPY . .
RUN dotnet publish NetStarter.Api/NetStarter.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

RUN mkdir -p /app/wwwroot/uploads

COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

HEALTHCHECK --interval=30s --timeout=5s --start-period=10s --retries=3 \
  CMD curl -f http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "NetStarter.Api.dll"]
