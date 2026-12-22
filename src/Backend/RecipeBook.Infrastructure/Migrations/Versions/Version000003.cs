using FluentMigrator;

namespace RecipeBook.Infrastructure.Migrations.Versions;

[Migration(DatabaseVersions.TABLE_VERIFICATION_CODES, "Creating VerificationCodes table")]
public class Version000003 : ForwardOnlyMigration
{
    public override void Up()
    {
        Create.Table("VerificationCodes")
            .WithColumn("Id").AsGuid().PrimaryKey().NotNullable()
            .WithColumn("Active").AsBoolean().NotNullable().WithDefaultValue(true)
            .WithColumn("CreatedAt").AsDateTime().NotNullable()
            .WithColumn("Code").AsString(6).NotNullable()
            .WithColumn("Type").AsString(50).NotNullable()
            .WithColumn("UserId").AsGuid().NotNullable()
                .ForeignKey("FK_VerificationCodes_User_UserId", "Users", "Id");
    }
}
