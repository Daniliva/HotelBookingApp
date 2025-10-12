FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["Presentation.MVC/Presentation.MVC.csproj", "Presentation.MVC/"]
COPY ["Domain/Domain.csproj", "Domain/"]
COPY ["Application/Application.csproj", "Application/"]
COPY ["Infrastructure/Infrastructure.csproj", "Infrastructure/"]
RUN dotnet restore "Presentation.MVC/Presentation.MVC.csproj"
COPY . .
WORKDIR "/src/Presentation.MVC"
RUN dotnet build "Presentation.MVC.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Presentation.MVC.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Presentation.MVC.dll"]