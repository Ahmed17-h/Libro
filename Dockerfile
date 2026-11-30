# ---- build stage ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Libro/Libro.csproj Libro/
RUN dotnet restore Libro/Libro.csproj
COPY Libro/ Libro/
RUN dotnet publish Libro/Libro.csproj -c Release -o /app/publish --no-restore

# ---- runtime stage ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
# Serilog writes log files to /app/Logs, so the non-root user must own it
RUN mkdir -p /app/Logs && chown -R $APP_UID /app/Logs
USER $APP_UID
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Libro.dll"]
