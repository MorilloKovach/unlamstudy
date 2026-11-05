FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY UnlamStudy.sln ./
COPY UnlamStudy.Domain/UnlamStudy.Domain.csproj UnlamStudy.Domain/
COPY UnlamStudy.Application/UnlamStudy.Application.csproj UnlamStudy.Application/
COPY UnlamStudy.Infrastructure/UnlamStudy.Infrastructure.csproj UnlamStudy.Infrastructure/
COPY UnlamStudy.Api/UnlamStudy.Api.csproj UnlamStudy.Api/

RUN dotnet restore UnlamStudy.Api/UnlamStudy.Api.csproj

COPY . .
RUN dotnet publish UnlamStudy.Api/UnlamStudy.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "UnlamStudy.Api.dll"]
