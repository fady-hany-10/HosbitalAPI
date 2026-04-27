using Microsoft.EntityFrameworkCore;
// تأكد أن الـ namespace مطابق لبقية الملفات
namespace HosbitalAPI
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // هذا السطر هو المسؤول عن إنشاء جدول المستشفيات
        // اسم الجدول في السيكوال سيكون Hospitals (جمع) 
        // بينما نوع البيانات داخله هو Hospital (الموديل المفرد)
        public DbSet<Hospital> Hospitals { get; set; }
    }
}
