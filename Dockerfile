FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Krznaric_AADBDT/Krznaric_AADBDT.csproj Krznaric_AADBDT/
RUN dotnet restore Krznaric_AADBDT/Krznaric_AADBDT.csproj
COPY Krznaric_AADBDT/ Krznaric_AADBDT/
RUN dotnet publish Krznaric_AADBDT/Krznaric_AADBDT.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Krznaric_AADBDT.dll"]