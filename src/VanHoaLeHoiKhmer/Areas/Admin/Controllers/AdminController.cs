using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace VanHoaLeHoiKhmer.Areas.Admin.Controllers;
[Area("Admin"), Authorize(Roles = "Admin")]
public abstract class AdminController : Controller { }
