# ---------- Build stage ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy only project files first so `dotnet restore` is cached until a .csproj changes
COPY BookStore.sln ./
COPY BookStore.API/BookStore.API.csproj BookStore.API/
COPY BookStore.BusinessLayer/BookStore.BusinessLayer.csproj BookStore.BusinessLayer/
COPY BookStore.RepositoryLayer/BookStore.RepositoryLayer.csproj BookStore.RepositoryLayer/
COPY BookStore.ModelLayer/BookStore.ModelLayer.csproj BookStore.ModelLayer/
RUN dotnet restore BookStore.API/BookStore.API.csproj

# Now copy the rest and publish
COPY . .
RUN dotnet publish BookStore.API/BookStore.API.csproj -c Release -o /app/publish --no-restore

# ---------- Runtime stage ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "BookStore.API.dll"]
