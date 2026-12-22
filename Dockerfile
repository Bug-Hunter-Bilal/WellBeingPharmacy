
# Stage 1: Build the application
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy project file and restore dependencies
COPY ["WellBeingPharmacy.csproj", "./"]
RUN dotnet restore "WellBeingPharmacy.csproj"

# Copy the remaining project files
COPY . .

# Build and publish the application
RUN dotnet publish "WellBeingPharmacy.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# Stage 2: Run the application
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

# Configure the application port
ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

# Copy published application
COPY --from=build /app/publish .

# Start the application
ENTRYPOINT ["dotnet", "WellBeingPharmacy.dll"]
