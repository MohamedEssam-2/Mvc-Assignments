
namespace Demo_DAL.Data.Configurations
{
    internal class DepartmentConfigrations : IEntityTypeConfiguration<Department>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Department> builder)
        {
            builder.Property(d=>d.Id).UseIdentityColumn(10,10);
            builder.Property(d => d.Name).HasColumnType("varchar(20)");
            builder.Property(d => d.Code).HasColumnType("varchar(20)");
            builder.Property(d=>d.Created_On).HasDefaultValueSql("getdate()");
            builder.Property(d=>d.Modified_On).HasComputedColumnSql("getdate()");


        }
    }
}
