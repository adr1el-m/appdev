FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY StarLink.csproj ./
RUN dotnet restore StarLink.csproj
COPY *.cs ./
COPY Data/ Data/
COPY Pages/ Pages/
COPY wwwroot/ wwwroot/
RUN dotnet publish StarLink.csproj -c Release --no-restore -o /publish -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /publish/ ./
COPY output/implementation-2026-11-22/classroom-walkthrough.pdf ./classroom-walkthrough.pdf
ENV STARLINK_DATA_DIR=/data/guroup/workspace HOME=/data/guroup DOTNET_gcServer=0 ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
# A missing volume must fail the deployment instead of silently creating a disposable database.
ENTRYPOINT ["sh", "-ec", "umask 077; if ! grep -q ' /data ' /proc/self/mountinfo; then echo 'Mount persistent storage at /data' >&2; exit 1; fi; exec dotnet StarLink.dll --urls http://0.0.0.0:${PORT:-8080}"]
