FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/FreightDispatch.Domain/FreightDispatch.Domain.csproj", "src/FreightDispatch.Domain/"]
COPY ["src/FreightDispatch.Application/FreightDispatch.Application.csproj", "src/FreightDispatch.Application/"]
COPY ["src/FreightDispatch.Infrastructure/FreightDispatch.Infrastructure.csproj", "src/FreightDispatch.Infrastructure/"]
COPY ["src/FreightDispatch.API/FreightDispatch.API.csproj", "src/FreightDispatch.API/"]
RUN dotnet restore "src/FreightDispatch.API/FreightDispatch.API.csproj"

COPY . .
RUN dotnet publish "src/FreightDispatch.API/FreightDispatch.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "FreightDispatch.API.dll"]
