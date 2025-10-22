using Microsoft.EntityFrameworkCore;
using QuanLyChiTieu.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyChiTieu.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<ChiTieuItem> ChiTieuItems { get; set; }

        public AppDbContext() { }

        // Option 1: sử dụng connection string cứng (đơn giản)
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var dbPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "QuanLyChiTieu",
                    "chiTieu.db");

                Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);

                optionsBuilder.UseSqlite($"Data Source={dbPath}");
            }
        }

        // Option 2: nếu bạn muốn inject connection string qua DI, thêm constructor nhận DbContextOptions
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}
