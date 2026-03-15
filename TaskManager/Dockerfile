# Build and run from solution root: docker build -f TaskManager/Dockerfile -t taskmanager .
# Linux base images work with Docker Desktop (Linux containers) and most hosts.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy project files so restore can resolve dependencies
COPY ["TaskManager/TaskManager.csproj", "TaskManager/"]
COPY ["Application/Application.csproj", "Application/"]
COPY ["Domain/Domain.csproj", "Domain/"]
COPY ["Infrastructures/Infrastructures.csproj", "Infrastructures/"]

RUN dotnet restore "TaskManager/TaskManager.csproj"

COPY . .
WORKDIR "/src/TaskManager"
RUN dotnet build "TaskManager.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "TaskManager.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TaskManager.dll"]
