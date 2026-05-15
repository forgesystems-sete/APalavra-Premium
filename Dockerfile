RUN dotnet restore APalavra.Web/APalavra.Web.csproj
RUN dotnet publish APalavra.Web/APalavra.Web.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app .

ENV ASPNETCORE_URLS=http://+:8080
ENV DatabaseProvider=SQLite
ENV ConnectionStrings__Default="Data Source=apalavra-premium.db"

EXPOSE 8080
ENTRYPOINT ["dotnet", "APalavra.Web.dll"]
