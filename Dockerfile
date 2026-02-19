FROM mcr.microsoft.com/dotnet/framework/sdk:4.8

WORKDIR /src

# Copy repository files
COPY . /src

# Build the solution (Windows containers required to run this image)
RUN msbuild Resturent-Manegement-System\ResturentBillingSystem.sln /p:Configuration=Debug
