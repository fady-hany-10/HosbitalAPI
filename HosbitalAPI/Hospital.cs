using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // لازم تضيف الـ us
[Table("Hospitals")] // ده بيجبر الكود يكلم جدول Hospital اللي في صورتك بالظبط

public class Hospital
{
    [Key] // دي بتقوله إن ده المفتاح الأساسي
    public int Id { get; set; }
    
    [Required(ErrorMessage = "اسم المستشفى مطلوب")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "الاسم يجب أن يكون بين 3 إلى 100 حرف")]
    public string Name { get; set; }

    // 3. رقم الهاتف (إجباري ومعاه تحقق من الصيغة)
    [Required(ErrorMessage = "رقم الهاتف مطلوب")]
    [Phone(ErrorMessage = "صيغة رقم الهاتف غير صحيحة")]
    [MaxLength(15, ErrorMessage = "رقم الهاتف طويل جداً")]
    public string PhoneNumber { get; set; }

    // 4. البريد الإلكتروني (اختياري بس لو اتكتب لازم يكون صح)
    [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة")]
    public string? Email { get; set; }

    // 5. المحافظة أو المنطقة
    [Required(ErrorMessage = "اسم المحافظة مطلوب")]
    public required string Governorate { get; set; }

    // 6. تاريخ الإضافة (بيتحط أوتوماتيك لو عايز)
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // 7. حالة الحذف (لو هتعمل Soft Delete مستقبلاً)
    public bool IsDeleted { get; set; } = false;


    public bool IsApproved { get; internal set; }
}
