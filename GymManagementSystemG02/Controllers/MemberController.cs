using GymManagementSystemG02.Services.Interfaces;
using GymManagementSystemG02.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystemG02.Controllers
{
    public class MemberController : Controller
    {
        private const string MembersFolder = "members";

        private readonly IMemberService _memberService;
        private readonly IAttachmentService _attachmentService;

        public MemberController(IMemberService memberService, IAttachmentService attachmentService)
        {
            _memberService = memberService;
            _attachmentService = attachmentService;
        }

        // GET /Member/Picture?name=...
        // Photos live outside wwwroot, so static files can't serve them; this streams one back.
        [HttpGet]
        public async Task<IActionResult> Picture(string name, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(name))
                return NotFound();

            var file = await _attachmentService.GetFileAsync(name, MembersFolder, ct);

            if (file is null)
                return NotFound();

            return File(file.Value.Stream, file.Value.ContentType);
        }

        // GET /Member
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);

            return View(members);
        }

        // GET /Member/Details/5
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid member id";
                return RedirectToAction(nameof(Index));
            }

            var member = await _memberService.GetMemberDetailsAsync(id, ct);

            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        // GET /Member/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST /Member/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
        {
            // Gate 1: the shape of the data (annotations)
            if (!ModelState.IsValid)
                return View(model);

            // Gate 2: the rules that need the database (unique email / phone)
            var result = await _memberService.CreateMemberAsync(model, ct);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Email or phone is already used by another member");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member created successfully";
            return RedirectToAction(nameof(Index));
        }

        // GET /Member/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid member id";
                return RedirectToAction(nameof(Index));
            }

            var member = await _memberService.GetMemberToUpdateAsync(id, ct);

            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        // POST /Member/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, MemberToUpdateViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _memberService.UpdateMemberAsync(id, model, ct);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Member not found, or the email or phone is already used by another member");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member updated successfully";
            return RedirectToAction(nameof(Index));
        }

        // GET /Member/Delete/5  ->  "Are you sure?" page
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid member id";
                return RedirectToAction(nameof(Index));
            }

            var member = await _memberService.GetMemberToDeleteAsync(id, ct);

            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        // POST /Member/Delete/5  ->  the button confirms
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _memberService.RemoveMemberAsync(id, ct);

            if (result)
                TempData["SuccessMessage"] = "Member deleted successfully";
            else
                TempData["ErrorMessage"] = "Member can't be deleted (not found, or it has an active membership)";

            return RedirectToAction(nameof(Index));
        }
    }
}
