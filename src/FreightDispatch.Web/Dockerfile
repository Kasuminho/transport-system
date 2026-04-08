FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/FreightDispatch.Domain/FreightDispatch.Domain.csproj", "src/FreightDispatch.Domain/"]
COPY ["src/FreightDispatch.Application/FreightDispatch.Application.csproj", "src/FreightDispatch.Application/"]
COPY ["src/FreightDispatch.Web/FreightDispatch.Web.csproj", "src/FreightDispatch.Web/"]
RUN dotnet restore "src/FreightDispatch.Web/FreightDispatch.Web.csproj"

COPY . .
RUN dotnet publish "src/FreightDispatch.Web/FreightDispatch.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8081
ENV ASPNETCORE_URLS=http://+:8081
ENTRYPOINT ["dotnet", "FreightDispatch.Web.dll"]
