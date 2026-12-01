FROM mcr.microsoft.com/dotnet/sdk:3.1 AS build
WORKDIR /src

COPY webapi.csproj ./
RUN dotnet restore webapi.csproj
COPY . .
RUN dotnet publish webapi.csproj --configuration Release --output /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:3.1
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://0.0.0.0:5000
EXPOSE 5000
ENTRYPOINT ["dotnet", "webapi.dll"]
