# Use the official .NET SDK image for build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy csproj and restore
COPY *.sln .
COPY NextStake.Web/*.csproj ./NextStake.Web/
RUN dotnet restore

# Copy everything else and build
COPY . .
WORKDIR /app/NextStake.Web
RUN dotnet publish -c Release -o out

# Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/NextStake.Web/out ./
ENTRYPOINT ["dotnet", "NextStake.Web.dll"]
