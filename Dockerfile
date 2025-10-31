# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /app

# Copy source code & solution 
COPY ./src ./src
COPY ./*.sln ./

# Restore dependencies
WORKDIR /app/src/Api
RUN dotnet restore

# Publish 
RUN dotnet publish -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 5203

ENTRYPOINT ["dotnet", "Api.dll"]

