// using Car.Model;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.EntityFrameworkCore.Metadata.Builders;
//
// namespace DataAccessLayer.ENtityConfigurations;
//
// public class CarModelEntityConfiguration : IEntityTypeConfiguration<CarModel>
// {
//     public void Configure(EntityTypeBuilder<CarModel> builder)
//     {
//         builder.HasKey(c => c.Id);
//         
//         builder.Property(c => c.Id)
//             .IsRequired();
//
//         builder.Property(c => c.Color)
//             .IsRequired()
//             .HasMaxLength(100);
//     }
// }