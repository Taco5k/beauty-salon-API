FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY Stage.Core/Stage.Core.csproj Stage.Core/
RUN dotnet restore Stage.Core/Stage.Core.csproj
COPY Stage.Core/ Stage.Core/
RUN dotnet publish Stage.Core/Stage.Core.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
ENTRYPOINT ["dotnet", "Stage.Core.dll"]
