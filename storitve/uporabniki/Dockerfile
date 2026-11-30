FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS gradnja
WORKDIR /src

COPY src/Uporabniki/Uporabniki.csproj ./
RUN dotnet restore

COPY src/Uporabniki/ ./
RUN dotnet publish -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine
WORKDIR /app
COPY --from=gradnja /app ./
USER $APP_UID
ENTRYPOINT ["dotnet", "Uporabniki.dll"]
