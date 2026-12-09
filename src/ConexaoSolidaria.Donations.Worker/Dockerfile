FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Directory.Build.props", "./"]
COPY ["src/ConexaoSolidaria.Contracts/ConexaoSolidaria.Contracts.csproj", "src/ConexaoSolidaria.Contracts/"]
COPY ["src/ConexaoSolidaria.Donations.Worker/ConexaoSolidaria.Donations.Worker.csproj", "src/ConexaoSolidaria.Donations.Worker/"]
RUN dotnet restore "src/ConexaoSolidaria.Donations.Worker/ConexaoSolidaria.Donations.Worker.csproj"
COPY src/ src/
RUN dotnet publish "src/ConexaoSolidaria.Donations.Worker/ConexaoSolidaria.Donations.Worker.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
USER $APP_UID
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ConexaoSolidaria.Donations.Worker.dll"]
