FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Back-end-clases.csproj", "./"]
RUN dotnet restore "Back-end-clases.csproj"
COPY . .
RUN dotnet publish "Back-end-clases.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["sh", "-c", "dotnet Back-end-clases.dll --urls http://+:${PORT:-8080}"]
