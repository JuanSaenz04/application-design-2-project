FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /app
COPY ./src/API/API.csproj ./src/API/
COPY ./src/DataAccess/DataAccess.csproj ./src/DataAccess/
COPY ./src/Domain/Domain.csproj ./src/Domain/
COPY ./src/DTOs/DTOs.csproj ./src/DTOs/
COPY ./src/ServiceFactory/ServiceFactory.csproj ./src/ServiceFactory/
COPY ./src/Services/Services.csproj ./src/Services/

RUN dotnet restore ./src/API/API.csproj

COPY ./src ./src

RUN dotnet publish ./src/API/API.csproj -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:8.0

WORKDIR /app
COPY --from=build /app/out .

# Expose the default port (can be overridden via environment variable)
EXPOSE 8080

# Set default environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "API.dll"]
