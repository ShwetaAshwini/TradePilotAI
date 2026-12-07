FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY backend/. ./backend/
WORKDIR /src/backend
RUN dotnet restore TradePilot.API/TradePilot.API.csproj
RUN dotnet publish TradePilot.API/TradePilot.API.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "TradePilot.API.dll"]
