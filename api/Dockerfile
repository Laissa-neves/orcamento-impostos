FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
# só os projetos primeiro, para o restore ficar em cache enquanto o código muda
COPY Directory.Build.props OrcamentoImpostos.sln ./
COPY src/OrcamentoImpostos.Domain/OrcamentoImpostos.Domain.csproj src/OrcamentoImpostos.Domain/
COPY src/OrcamentoImpostos.Application/OrcamentoImpostos.Application.csproj src/OrcamentoImpostos.Application/
COPY src/OrcamentoImpostos.Infrastructure/OrcamentoImpostos.Infrastructure.csproj src/OrcamentoImpostos.Infrastructure/
COPY src/OrcamentoImpostos.Api/OrcamentoImpostos.Api.csproj src/OrcamentoImpostos.Api/
RUN dotnet restore src/OrcamentoImpostos.Api/OrcamentoImpostos.Api.csproj
COPY src ./src
RUN dotnet publish src/OrcamentoImpostos.Api/OrcamentoImpostos.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
# fontconfig para o QuestPDF e curl para o healthcheck
RUN apt-get update \
  && apt-get install -y --no-install-recommends libfontconfig1 curl \
  && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=8080
USER app
EXPOSE 8080
ENTRYPOINT ["dotnet", "OrcamentoImpostos.Api.dll"]
