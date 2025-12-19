# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore
COPY ["mdo-test.csproj", "."]
RUN dotnet restore "mdo-test.csproj"

# Copy everything and build
COPY . .
RUN dotnet build "mdo-test.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "mdo-test.csproj" -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Copy published app
COPY --from=publish /app/publish .

# Set entry point
ENTRYPOINT ["dotnet", "mdo-test.dll"]