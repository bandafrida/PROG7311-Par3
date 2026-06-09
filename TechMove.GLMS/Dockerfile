FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build

WORKDIR /app

COPY . ./

RUN dotnet restore ./TechMove.GLMS.csproj

RUN dotnet publish ./TechMove.GLMS.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview

WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "TechMove.GLMS.dll"]