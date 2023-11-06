FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 7001
EXPOSE 7002

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files
COPY ["UserPortal.Api/UserPortal.Api.csproj", "UserPortal.Api/"]
COPY ["UserPortal.Core/UserPortal.Core.csproj", "UserPortal.Core/"]
COPY ["UserPortal.Infrastructure/UserPortal.Infrastructure.csproj", "UserPortal.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "UserPortal.Api/UserPortal.Api.csproj"

# Copy all source files
COPY . .

# Build the application
WORKDIR "/src/UserPortal.Api"
RUN dotnet build "UserPortal.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "UserPortal.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Environment variables
ENV ASPNETCORE_URLS=http://+:7001;https://+:7002
ENV ASPNETCORE_ENVIRONMENT=Development

ENTRYPOINT ["dotnet", "UserPortal.Api.dll"]
