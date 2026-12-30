# ------------------ Stage 1: Build the application ------------------
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY ["src/HelloDevOps3.Api/HelloDevOps3.Api.csproj", "src/HelloDevOps3.Api/"]
RUN dotnet restore "src/HelloDevOps3.Api/HelloDevOps3.Api.csproj"

COPY src/ src/
RUN dotnet publish "src/HelloDevOps3.Api/HelloDevOps3.Api.csproj" -c Release -o /app/publish --no-restore

# ------------------ Stage 2: Build the runtime image ------------------
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ARG APP_VERSION=dev
ENV APP_VERSION=$APP_VERSION

ENV ASPNETCORE_HTTP_PORTS="8080;8081;8082"
EXPOSE 8080 8081 8082
USER $APP_UID
ENTRYPOINT ["dotnet", "HelloDevOps3.Api.dll"]


