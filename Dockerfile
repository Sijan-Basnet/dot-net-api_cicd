# Stage 1: build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY learn_cicd/learn_cicd.csproj learn_cicd/
RUN dotnet restore learn_cicd/learn_cicd.csproj
COPY learn_cicd/ learn_cicd/
RUN dotnet publish learn_cicd/learn_cicd.csproj -c Release -o /app

# Stage 2: run
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "learn_cicd.dll"]
