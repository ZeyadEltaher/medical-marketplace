using Medical.DAL.Context;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Medical.DAL.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261203160000_AddLicenseFullTextSearch")]
partial class AddLicenseFullTextSearch
{
}
