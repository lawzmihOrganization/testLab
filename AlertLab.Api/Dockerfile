FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY AlertLab.Api/AlertLab.Api.csproj AlertLab.Api/
RUN dotnet restore AlertLab.Api/AlertLab.Api.csproj
COPY AlertLab.Api/ AlertLab.Api/
RUN dotnet publish AlertLab.Api/AlertLab.Api.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
ENTRYPOINT ["dotnet", "AlertLab.Api.dll"]
