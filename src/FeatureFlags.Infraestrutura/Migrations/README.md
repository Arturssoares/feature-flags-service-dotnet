dotnet tool install --global dotnet-ef
dotnet ef migrations add Inicial -p ./src/FeatureFlags.Infraestrutura -s ./src/FeatureFlags.Api
dotnet ef database update -p ./src/FeatureFlags.Infraestrutura -s ./src/FeatureFlags.Api
