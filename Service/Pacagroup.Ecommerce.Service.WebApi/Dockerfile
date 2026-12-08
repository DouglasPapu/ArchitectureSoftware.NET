FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build-env
WORKDIR /src
COPY . .
WORKDIR /src/Service/Pacagroup.Ecommerce.Service.WebApi
RUN dotnet restore
RUN dotnet publish -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build-env /src/Service/Pacagroup.Ecommerce.Service.WebApi/out ./

ENTRYPOINT [ "dotnet", "Pacagroup.Ecommerce.Service.WebApi.dll" ]
