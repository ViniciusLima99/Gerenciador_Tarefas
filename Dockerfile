FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY gerenciadorTarefas/gerenciadorTarefas.csproj gerenciadorTarefas/
RUN dotnet restore gerenciadorTarefas/gerenciadorTarefas.csproj
COPY gerenciadorTarefas/ gerenciadorTarefas/
RUN dotnet publish gerenciadorTarefas/gerenciadorTarefas.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080 \
    ConnectionStrings__DefaultConnection="Data Source=/data/tarefas.db"
VOLUME /data
EXPOSE 8080
ENTRYPOINT ["dotnet", "gerenciadorTarefas.dll"]
