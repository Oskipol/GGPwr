FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY GGPwr.Api/GGPwr.Api.csproj GGPwr.Api/
RUN dotnet restore GGPwr.Api/GGPwr.Api.csproj
COPY . .
RUN dotnet publish GGPwr.Api/GGPwr.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "GGPwr.Api.dll"]