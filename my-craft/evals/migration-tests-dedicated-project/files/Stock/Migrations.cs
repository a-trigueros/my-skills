using FluentMigrator;

namespace Stock;

[Migration(1)]
public sealed class CreateItems : Migration
{
    public override void Up()
    {
        Create.Table("Items")
            .WithColumn("Id").AsGuid().PrimaryKey()
            .WithColumn("Label").AsString(200).NotNullable()
            .WithColumn("Quantity").AsInt32().NotNullable();
    }

    public override void Down()
    {
        Delete.Table("Items");
    }
}

[Migration(2)]
public sealed class AddDiscontinued : Migration
{
    public override void Up()
    {
        Alter.Table("Items").AddColumn("Discontinued").AsBoolean().Nullable();
    }

    public override void Down()
    {
        Delete.Column("Discontinued").FromTable("Items");
    }
}
