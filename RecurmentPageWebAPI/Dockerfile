# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# ‰”Œ „·›«  «·„‘—Ê⁄ «·—∆Ì”Ì… ›ﬁÿ
COPY *.csproj ./

# «” —Ã«⁄ «·Õ“„
RUN dotnet restore

# ‰”Œ ﬂ· «·„·›«  «·√Œ—Ï
COPY . ./

# »‰«¡ «·„‘—Ê⁄ Ê‰‘—Â ›Ì „Ã·œ out
RUN dotnet publish -c Release -o out

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# ‰”Œ «·„‘—Ê⁄ «·„»‰Ì „‰ „—Õ·… «·»‰«¡
COPY --from=build /app/out .

# › Õ «·»Ê—  8080 ·√‰ Render Ì” Œœ„Â
EXPOSE 8080

# Tell ASP.NET Core to listen on port 8080
ENV ASPNETCORE_URLS=http://+:8080

#  ‘€Ì· «·„‘—Ê⁄
ENTRYPOINT ["dotnet", "RecurmentPageWebAPI.dll"]
