# Stage 1: Build & Publish
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/NiceCoffee/NiceCoffee.csproj src/NiceCoffee/
RUN dotnet restore src/NiceCoffee/NiceCoffee.csproj

COPY src/NiceCoffee/ src/NiceCoffee/
RUN dotnet publish src/NiceCoffee/NiceCoffee.csproj -c Release -o /app/publish --no-restore

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

RUN adduser --disabled-password --gecos "" appuser && chown -R appuser /app
USER appuser

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "NiceCoffee.dll"]
