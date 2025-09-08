# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Employee_Management.Api/Employee_Management.Api.csproj", "Employee_Management.Api/"]
COPY ["Employee_Management.Service/Employee_Management.Bussiness.csproj", "Employee_Management.Service/"]
COPY ["Employee_Management.Bussiness/Employee_Management.Data.csproj", "Employee_Management.Bussiness/"]
COPY ["Employee_Management.Entity/Employee_Management.Entity.csproj", "Employee_Management.Entity/"]
RUN dotnet restore "./Employee_Management.Api/Employee_Management.Api.csproj"
COPY . .
WORKDIR "/src/Employee_Management.Api"
RUN dotnet build "./Employee_Management.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Employee_Management.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Employee_Management.Api.dll"]