# 1. Base image ASP.NET
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

# 2. SDK image per build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# 3. Copia solution e csproj (tutti nella root)
COPY *.sln ./
COPY *.csproj ./

# 4. Restore
RUN dotnet restore

# 5. Copia tutto e pubblica
COPY . ./
RUN dotnet publish -c Release -o /app/publish

# 6. Runtime finale
FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "NextStake.Web.dll"]
