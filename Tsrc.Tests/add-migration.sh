read -p "Migration name: " MIGRATION_NAME

if [[ -z "$MIGRATION_NAME" ]]; then
  echo "Error: migration name cannot be empty."
  exit 1
fi

dotnet ef migrations add "$MIGRATION_NAME" \
  --project ../Tsrc.Application/Tsrc.Application.csproj \
  --startup-project . \
  --output-dir Infrastructure/Persistence/EfMigrations \
  --context AppDbContext