# Stage 1: Build & Publish ASP.NET Core 8 Web API
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY QuanLyBanHang.csproj ./
RUN dotnet restore QuanLyBanHang.csproj

COPY . .
RUN dotnet publish QuanLyBanHang.csproj -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime ASP.NET Core 8 (Linux)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "QuanLyBanHang.dll"]
