FROM mcr.microsoft.com/dotnet/aspnet:10.0.9 AS base

WORKDIR /app
EXPOSE 8080

FROM mcr.Microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /source

COPY ["Server/ServerApi.csproj", "Server/"]
COPY ["../Application/Application.csproj", "Application/"]
COPY ["../Infrastructure/Infrastructure.csproj", "Infrastructure/"]

RUN dotnet restore "Server/ServerApi.csproj"
COPY . .

RUN dotnet build "Server/ServerApi.csproj" -c $BUILD_CONFIGURATION -o /app/build


FROM build AS publish 
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Server/ServerApi.csproj" -c $BUILD_CONFIGURATON -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ServerApi.dll"]









