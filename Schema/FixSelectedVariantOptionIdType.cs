using FluentMigrator;

namespace EStore.Schema;

[Migration(2026012802)]
public class FixSelectedVariantOptionIdType : Migration
{
    public override void Up()
    {
        // Fix the OptionEntityId column type from TEXT to INTEGER
        // PostgreSQL requires explicit casting
        Execute.Sql(@"
            ALTER TABLE ""SelectedVariantEntity""
            ALTER COLUMN ""OptionEntityId""
            TYPE INTEGER USING ""OptionEntityId""::INTEGER;
        ");
    }

    public override void Down()
    {
        // Revert back to string if needed
        Execute.Sql(@"
            ALTER TABLE ""SelectedVariantEntity""
            ALTER COLUMN ""OptionEntityId""
            TYPE TEXT;
        ");
    }
}
