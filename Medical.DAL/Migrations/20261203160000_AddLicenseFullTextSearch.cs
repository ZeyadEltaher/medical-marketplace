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

            IF NOT EXISTS (SELECT 1 FROM sys.fulltext_catalogs WHERE name = N'MedicalSearchCatalog')
                CREATE FULLTEXT CATALOG MedicalSearchCatalog AS DEFAULT;

            CREATE FULLTEXT INDEX ON dbo.Licenses
            (
                TradeName LANGUAGE 1033,
                ActiveIngredients LANGUAGE 1033,
                DosageForm LANGUAGE 1033,
                RegistrationNumber LANGUAGE 1033,
                CurrentOwnerCompany LANGUAGE 1033
            )
            KEY INDEX PK_Licenses ON MedicalSearchCatalog WITH CHANGE_TRACKING AUTO;

            CREATE FULLTEXT INDEX ON dbo.Products
            (
                Name LANGUAGE 1033,
                Describtion LANGUAGE 1033
            )
            KEY INDEX PK_Products ON MedicalSearchCatalog WITH CHANGE_TRACKING AUTO;

            CREATE FULLTEXT INDEX ON dbo.AspNetUsers
            (
                UserName LANGUAGE 1033,
                Email LANGUAGE 1033,
                PhoneNumber LANGUAGE 1033
            )
            KEY INDEX PK_AspNetUsers ON MedicalSearchCatalog WITH CHANGE_TRACKING AUTO;

            CREATE FULLTEXT INDEX ON dbo.UserProfiles
            (
                FirstName LANGUAGE 1033,
                LastName LANGUAGE 1033
            )
            KEY INDEX PK_UserProfiles ON MedicalSearchCatalog WITH CHANGE_TRACKING AUTO;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF EXISTS (SELECT 1 FROM sys.fulltext_indexes WHERE object_id = OBJECT_ID(N'dbo.Licenses'))
                DROP FULLTEXT INDEX ON dbo.Licenses;
            IF EXISTS (SELECT 1 FROM sys.fulltext_indexes WHERE object_id = OBJECT_ID(N'dbo.Products'))
                DROP FULLTEXT INDEX ON dbo.Products;
            IF EXISTS (SELECT 1 FROM sys.fulltext_indexes WHERE object_id = OBJECT_ID(N'dbo.AspNetUsers'))
                DROP FULLTEXT INDEX ON dbo.AspNetUsers;
            IF EXISTS (SELECT 1 FROM sys.fulltext_indexes WHERE object_id = OBJECT_ID(N'dbo.UserProfiles'))
                DROP FULLTEXT INDEX ON dbo.UserProfiles;
            IF EXISTS (SELECT 1 FROM sys.fulltext_catalogs WHERE name = N'MedicalSearchCatalog')
                DROP FULLTEXT CATALOG MedicalSearchCatalog;
            """);
    }
}
