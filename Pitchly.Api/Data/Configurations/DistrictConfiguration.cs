using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pitchly.Api.Entities;

namespace Pitchly.Api.Data.Configurations;

public class DistrictConfiguration : IEntityTypeConfiguration<District>
{
    public void Configure(EntityTypeBuilder<District> builder)
    {
        builder.Property(d => d.Id).ValueGeneratedNever();

        builder.Property(d => d.Name).HasMaxLength(50);
        builder.HasIndex(d => d.Name).IsUnique();

        builder.HasData(
            new District { Id = 1, Name = "Adalar" },
            new District { Id = 2, Name = "Arnavutköy" },
            new District { Id = 3, Name = "Ataşehir" },
            new District { Id = 4, Name = "Avcılar" },
            new District { Id = 5, Name = "Bağcılar" },
            new District { Id = 6, Name = "Bahçelievler" },
            new District { Id = 7, Name = "Bakırköy" },
            new District { Id = 8, Name = "Başakşehir" },
            new District { Id = 9, Name = "Bayrampaşa" },
            new District { Id = 10, Name = "Beşiktaş" },
            new District { Id = 11, Name = "Beykoz" },
            new District { Id = 12, Name = "Beylikdüzü" },
            new District { Id = 13, Name = "Beyoğlu" },
            new District { Id = 14, Name = "Büyükçekmece" },
            new District { Id = 15, Name = "Çatalca" },
            new District { Id = 16, Name = "Çekmeköy" },
            new District { Id = 17, Name = "Esenler" },
            new District { Id = 18, Name = "Esenyurt" },
            new District { Id = 19, Name = "Eyüpsultan" },
            new District { Id = 20, Name = "Fatih" },
            new District { Id = 21, Name = "Gaziosmanpaşa" },
            new District { Id = 22, Name = "Güngören" },
            new District { Id = 23, Name = "Kadıköy" },
            new District { Id = 24, Name = "Kağıthane" },
            new District { Id = 25, Name = "Kartal" },
            new District { Id = 26, Name = "Küçükçekmece" },
            new District { Id = 27, Name = "Maltepe" },
            new District { Id = 28, Name = "Pendik" },
            new District { Id = 29, Name = "Sancaktepe" },
            new District { Id = 30, Name = "Sarıyer" },
            new District { Id = 31, Name = "Silivri" },
            new District { Id = 32, Name = "Sultanbeyli" },
            new District { Id = 33, Name = "Sultangazi" },
            new District { Id = 34, Name = "Şile" },
            new District { Id = 35, Name = "Şişli" },
            new District { Id = 36, Name = "Tuzla" },
            new District { Id = 37, Name = "Ümraniye" },
            new District { Id = 38, Name = "Üsküdar" },
            new District { Id = 39, Name = "Zeytinburnu" }
        );
    }
}