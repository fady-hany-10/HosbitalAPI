using HosbitalAPI;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class HospitalController : ControllerBase
{
    private readonly AppDbContext _context;

    public HospitalController(AppDbContext context)
    {
        _context = context;
    }

    // 1. عرض كل المستشفيات
    [HttpGet]
    public IActionResult GetAll()
    {
        // هذا الكود يجلب كل الأعمدة لكل الصفوف
        var hospitals = _context.Hospitals.ToList();
        return Ok(hospitals);
    }

    // 2. عرض مستشفى واحدة عن طريق الـ ID
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var hospital = _context.Hospitals.Find(id);
        if (hospital == null) return NotFound("المستشفى غير موجودة");
        return Ok(hospital);
    }

    // 3. إضافة مستشفى جديدة
    [HttpPost]
    public IActionResult Create(Hospital hospital)
    {
        if (!ModelState.IsValid) // لو البيانات فيها غلطة بناءً على الشروط اللي حطيناها فوق
        {
            return BadRequest(ModelState); // هيرجع الأخطاء لـ Swagger ويقوله إيه اللي غلط
        }

        _context.Hospitals.Add(hospital);
        _context.SaveChanges();
        return Ok(hospital);
    }

    // 4. تعديل بيانات مستشفى موجودة (الـ PUT اللي بتسأل عنه)
    [HttpPut("{id}")]
    public IActionResult Update(int id, Hospital updatedHospital)
    {
        var hospital = _context.Hospitals.Find(id);
        if (hospital == null) return NotFound("المستشفى غير موجودة");

        // تحديث البيانات
        hospital.Name = updatedHospital.Name;
        hospital.PhoneNumber = updatedHospital.PhoneNumber;
        hospital.Email = updatedHospital.Email;
        hospital.Governorate = updatedHospital.Governorate;
        hospital.IsApproved = updatedHospital.IsApproved;

        _context.SaveChanges();
        return Ok("تم التعديل بنجاح");
    }

    // 5. مسح مستشفى
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var hospital = _context.Hospitals.Find(id);
        if (hospital == null) return NotFound();

        _context.Hospitals.Remove(hospital); // للمسح النهائي من القاعدة
                                             // أو hospital.IsDeleted = true; لو عايز مسح منطقي بس

        _context.SaveChanges();
        return Ok("تم الحذف بنجاح");
    }
}