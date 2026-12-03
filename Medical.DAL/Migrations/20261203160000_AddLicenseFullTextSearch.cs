using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Medical.DAL.Migrations;

public partial class AddLicenseFullTextSearch : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF FULLTEXTSERVICEPROPERTY('IsFullTextInstalled') <> 1
                THROW 51000, 'SQL Server Full-Text Search is required by the Medical Search Engine.', 1;
            """, suppressTransaction: true);

        migrationBuilder.Sql("""
            IF NOT EXISTS (SELECT 1 FROM sys.fulltext_catalogs WHERE name = N'MedicalSearchCatalog')
                CREATE FULLTEXT CATALOG MedicalSearchCatalog;
            """, suppressTransaction: true);

        migrationBuilder.Sql("""
            CREATE FULLTEXT INDEX ON dbo.Licenses
            (
                TradeName LANGUAGE 0,
                ActiveIngredients LANGUAGE 0,
                DosageForm LANGUAGE 0,
                RegistrationNumber LANGUAGE 0,
                CurrentOwnerCompany LANGUAGE 0
            )
            KEY INDEX PK_Licenses ON MedicalSearchCatalog
            WITH CHANGE_TRACKING AUTO, STOPLIST = OFF;
            """, suppressTransaction: true);

        migrationBuilder.Sql("""
            CREATE FULLTEXT INDEX ON dbo.Products
            (
                Name LANGUAGE 0,
                Describtion LANGUAGE 0
            )
            KEY INDEX PK_Products ON MedicalSearchCatalog
            WITH CHANGE_TRACKING AUTO, STOPLIST = OFF;
            """, suppressTransaction: true);

        migrationBuilder.Sql("""
            CREATE FULLTEXT INDEX ON dbo.AspNetUsers
            (
                UserName LANGUAGE 0,
                Email LANGUAGE 0,
                PhoneNumber LANGUAGE 0
            )
            KEY INDEX PK_AspNetUsers ON MedicalSearchCatalog
            WITH CHANGE_TRACKING AUTO, STOPLIST = OFF;
            """, suppressTransaction: true);

        migrationBuilder.Sql("""
            CREATE FULLTEXT INDEX ON dbo.UserProfiles
            (
                FirstName LANGUAGE 0,
                LastName LANGUAGE 0
            )
            KEY INDEX PK_UserProfiles ON MedicalSearchCatalog
            WITH CHANGE_TRACKING AUTO, STOPLIST = OFF;
            """, suppressTransaction: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("IF EXISTS (SELECT 1 FROM sys.fulltext_indexes WHERE object_id = OBJECT_ID(N'dbo.Licenses')) DROP FULLTEXT INDEX ON dbo.Licenses;", suppressTransaction: true);
        migrationBuilder.Sql("IF EXISTS (SELECT 1 FROM sys.fulltext_indexes WHERE object_id = OBJECT_ID(N'dbo.Products')) DROP FULLTEXT INDEX ON dbo.Products;", suppressTransaction: true);
        migrationBuilder.Sql("IF EXISTS (SELECT 1 FROM sys.fulltext_indexes WHERE object_id = OBJECT_ID(N'dbo.AspNetUsers')) DROP FULLTEXT INDEX ON dbo.AspNetUsers;", suppressTransaction: true);
        migrationBuilder.Sql("IF EXISTS (SELECT 1 FROM sys.fulltext_indexes WHERE object_id = OBJECT_ID(N'dbo.UserProfiles')) DROP FULLTEXT INDEX ON dbo.UserProfiles;", suppressTransaction: true);
        migrationBuilder.Sql("IF EXISTS (SELECT 1 FROM sys.fulltext_catalogs WHERE name = N'MedicalSearchCatalog') DROP FULLTEXT CATALOG MedicalSearchCatalog;", suppressTransaction: true);
    }
}
