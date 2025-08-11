using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HelpdeskModule.Data;
using HelpdeskModule.Models;
using Microsoft.AspNetCore.Http;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using OfficeOpenXml;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Text.RegularExpressions;

namespace HelpdeskModule.Controllers
{
    public class ServiceTrackersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ServiceTrackersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ServiceTrackers/Index
        public async Task<IActionResult> Index(string searchTerm, string statusFilter, string startDate, string endDate, string sortOrder)
        {
            try
            {
                var employeeId = HttpContext.Session.GetInt32("EmployeeID");
                var role = HttpContext.Session.GetString("Role");
                Console.WriteLine($"Index action called at {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                Console.WriteLine($"Session - EmployeeID: {employeeId?.ToString() ?? "Null"}, Role: {role ?? "None"}");
                Console.WriteLine($"Parameters - searchTerm: {searchTerm ?? "None"}, statusFilter: {statusFilter ?? "None"}, startDate: {startDate ?? "None"}, endDate: {endDate ?? "None"}, sortOrder: {sortOrder ?? "None"}");

                var totalTickets = await _context.ServiceTrackers.CountAsync();
                Console.WriteLine($"Total tickets in ServiceTrackers table: {totalTickets}");

                var nullTicketsCount = await _context.ServiceTrackers
                    .CountAsync(t => t.EmployeeID == null);
                Console.WriteLine($"Tickets with null EmployeeID: {nullTicketsCount}");

                var allTicketIds = await _context.ServiceTrackers
                    .Select(t => t.TicketID)
                    .ToListAsync();
                Console.WriteLine($"All Ticket IDs: {string.Join(", ", allTicketIds)}");

                var query = _context.ServiceTrackers
                    .AsQueryable()
                    .Where(t => t.EmployeeID != null)
                    .Select(t => new ServiceTracker
                    {
                        TicketID = t.TicketID,
                        EmployeeID = t.EmployeeID,
                        CreatedByEmployeeID = t.CreatedByEmployeeID,
                        SubmissionDate = t.SubmissionDate,
                        EMP_NAME = t.EMP_NAME ?? "Unknown",
                        PHONE = t.PHONE ?? "N/A",
                        ProblemType = t.ProblemType,
                        SubCategory = t.SubCategory,
                        Description = t.Description ?? "",
                        Hold = t.Hold,
                        Resolved = t.Resolved,
                        DEPARTMENT = t.DEPARTMENT ?? "N/A",
                        BRANCH = t.BRANCH ?? "N/A",
                        MAILID = t.MAILID ?? "N/A",
                        FileData = t.FileData,
                        FileName = t.FileName,
                        HoldDate = t.HoldDate,
                        ResolvedDate = t.ResolvedDate,
                        ResolvedByEmployeeID = t.ResolvedByEmployeeID,
                        ResolutionComment = t.ResolutionComment ?? ""
                    });

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    searchTerm = searchTerm.Trim();
                    query = query.Where(t => t.TicketID.ToString().Contains(searchTerm) ||
                                             t.EmployeeID.Contains(searchTerm));
                    Console.WriteLine($"Applied search filter: {searchTerm}");
                }

                if (!string.IsNullOrEmpty(statusFilter))
                {
                    switch (statusFilter.ToLower())
                    {
                        case "resolved":
                            query = query.Where(t => t.Resolved == 'Y');
                            break;
                        case "onhold":
                            query = query.Where(t => t.Hold == 'Y');
                            break;
                        case "pending":
                            query = query.Where(t => t.Resolved == 'N' && t.Hold == 'N');
                            break;
                    }
                    Console.WriteLine($"Applied status filter: {statusFilter}");
                }

                if (!string.IsNullOrEmpty(startDate) && DateTime.TryParse(startDate, out var parsedStartDate))
                {
                    query = query.Where(t => t.SubmissionDate >= parsedStartDate);
                    Console.WriteLine($"Applied start date filter: {startDate}");
                }

                if (!string.IsNullOrEmpty(endDate) && DateTime.TryParse(endDate, out var parsedEndDate))
                {
                    query = query.Where(t => t.SubmissionDate <= parsedEndDate.Date.AddDays(1).AddTicks(-1));
                    Console.WriteLine($"Applied end date filter: {endDate}");
                }

                query = sortOrder == "asc" ? query.OrderBy(t => t.SubmissionDate) : query.OrderByDescending(t => t.SubmissionDate);
                Console.WriteLine($"Applied sort order: {sortOrder ?? "desc"}");

                var tickets = await query.ToListAsync();

                Console.WriteLine($"Tickets retrieved: {tickets.Count}");
                if (tickets.Any())
                {
                    var firstTicket = tickets.First();
                    Console.WriteLine($"First ticket: TicketID={firstTicket.TicketID}, EmployeeID={firstTicket.EmployeeID}, EMP_NAME={firstTicket.EMP_NAME}, PHONE={firstTicket.PHONE}, ProblemType={firstTicket.ProblemType}, SubCategory={firstTicket.SubCategory}, Description={firstTicket.Description}, FileName={firstTicket.FileName}, ResolvedByEmployeeID={firstTicket.ResolvedByEmployeeID}, ResolutionComment={firstTicket.ResolutionComment}");
                }

                ViewBag.SearchTerm = searchTerm;
                ViewBag.StatusFilter = statusFilter;
                ViewBag.StartDate = startDate;
                ViewBag.EndDate = endDate;
                ViewBag.SortOrder = sortOrder;

                ViewBag.StatusList = new List<SelectListItem>
                {
                    new SelectListItem { Value = "resolved", Text = "Resolved" },
                    new SelectListItem { Value = "onhold", Text = "On Hold" },
                    new SelectListItem { Value = "pending", Text = "Pending" }
                };

                TempData["DebugTicketCount"] = tickets.Count;
                if (tickets.Count == 0 && totalTickets > 0)
                {
                    TempData["Warning"] = $"No tickets displayed. {nullTicketsCount} tickets have missing EmployeeID and were excluded. Check the database for data integrity issues.";
                }
                return View(tickets ?? new List<ServiceTracker>());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in Index action: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
                }
                TempData["Error"] = $"An error occurred while loading tickets: {ex.Message}";
                TempData["DebugTicketCount"] = 0;
                return View(new List<ServiceTracker>());
            }
        }

        // GET: ServiceTrackers/ExportToExcel
        public async Task<IActionResult> ExportToExcel(string searchTerm, string statusFilter, string startDate, string endDate, string sortOrder)
        {
            try
            {
                var query = _context.ServiceTrackers
                    .AsQueryable()
                    .Where(t => t.EmployeeID != null);

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    searchTerm = searchTerm.Trim();
                    query = query.Where(t => t.TicketID.ToString().Contains(searchTerm) ||
                                             t.EmployeeID.Contains(searchTerm));
                }

                if (!string.IsNullOrEmpty(statusFilter))
                {
                    switch (statusFilter.ToLower())
                    {
                        case "resolved":
                            query = query.Where(t => t.Resolved == 'Y');
                            break;
                        case "onhold":
                            query = query.Where(t => t.Hold == 'Y');
                            break;
                        case "pending":
                            query = query.Where(t => t.Resolved == 'N' && t.Hold == 'N');
                            break;
                    }
                }

                if (!string.IsNullOrEmpty(startDate) && DateTime.TryParse(startDate, out var parsedStartDate))
                {
                    query = query.Where(t => t.SubmissionDate >= parsedStartDate);
                }

                if (!string.IsNullOrEmpty(endDate) && DateTime.TryParse(endDate, out var parsedEndDate))
                {
                    query = query.Where(t => t.SubmissionDate <= parsedEndDate.Date.AddDays(1).AddTicks(-1));
                }

                query = sortOrder == "asc" ? query.OrderBy(t => t.SubmissionDate) : query.OrderByDescending(t => t.SubmissionDate);

                var tickets = await query
                    .Select(t => new ServiceTracker
                    {
                        TicketID = t.TicketID,
                        EmployeeID = t.EmployeeID,
                        EMP_NAME = t.EMP_NAME ?? "Unknown",
                        ProblemType = t.ProblemType,
                        SubCategory = t.SubCategory,
                        Description = t.Description ?? "",
                        Hold = t.Hold,
                        Resolved = t.Resolved,
                        SubmissionDate = t.SubmissionDate,
                        PHONE = t.PHONE ?? "N/A",
                        DEPARTMENT = t.DEPARTMENT ?? "N/A",
                        BRANCH = t.BRANCH ?? "N/A",
                        MAILID = t.MAILID ?? "N/A",
                        FileName = t.FileName ?? "None",
                        HoldDate = t.HoldDate,
                        ResolvedDate = t.ResolvedDate,
                        ResolvedByEmployeeID = t.ResolvedByEmployeeID,
                        ResolutionComment = t.ResolutionComment ?? ""
                    })
                    .ToListAsync();

                using (var package = new ExcelPackage())
                {
                    var worksheet = package.Workbook.Worksheets.Add("Tickets");
                    worksheet.Cells[1, 1].Value = "Ticket ID";
                    worksheet.Cells[1, 2].Value = "Employee ID";
                    worksheet.Cells[1, 3].Value = "Employee Name";
                    worksheet.Cells[1, 4].Value = "Problem Type";
                    worksheet.Cells[1, 5].Value = "Sub-Category";
                    worksheet.Cells[1, 6].Value = "Description";
                    worksheet.Cells[1, 7].Value = "Status";
                    worksheet.Cells[1, 8].Value = "Submission Date";
                    worksheet.Cells[1, 9].Value = "Phone";
                    worksheet.Cells[1, 10].Value = "Department";
                    worksheet.Cells[1, 11].Value = "Branch";
                    worksheet.Cells[1, 12].Value = "Email";
                    worksheet.Cells[1, 13].Value = "File Name";
                    worksheet.Cells[1, 14].Value = "Hold Date";
                    worksheet.Cells[1, 15].Value = "Resolved Date";
                    worksheet.Cells[1, 16].Value = "Resolved By Employee ID";
                    worksheet.Cells[1, 17].Value = "Comment";

                    for (int i = 0; i < tickets.Count; i++)
                    {
                        var ticket = tickets[i];
                        worksheet.Cells[i + 2, 1].Value = ticket.TicketID;
                        worksheet.Cells[i + 2, 2].Value = ticket.EmployeeID;
                        worksheet.Cells[i + 2, 3].Value = ticket.EMP_NAME;
                        worksheet.Cells[i + 2, 4].Value = ticket.ProblemType.ToString();
                        worksheet.Cells[i + 2, 5].Value = ticket.SubCategory.ToString();
                        worksheet.Cells[i + 2, 6].Value = ticket.Description;
                        worksheet.Cells[i + 2, 7].Value = ticket.Resolved == 'Y' ? "Resolved" :
                                                         ticket.Hold == 'Y' ? "On Hold" : "Pending";
                        worksheet.Cells[i + 2, 8].Value = ticket.SubmissionDate.ToString("dd/MM/yyyy HH:mm");
                        worksheet.Cells[i + 2, 9].Value = ticket.PHONE;
                        worksheet.Cells[i + 2, 10].Value = ticket.DEPARTMENT;
                        worksheet.Cells[i + 2, 11].Value = ticket.BRANCH;
                        worksheet.Cells[i + 2, 12].Value = ticket.MAILID;
                        worksheet.Cells[i + 2, 13].Value = ticket.FileName;
                        worksheet.Cells[i + 2, 14].Value = ticket.HoldDate?.ToString("dd/MM/yyyy HH:mm") ?? "N/A";
                        worksheet.Cells[i + 2, 15].Value = ticket.ResolvedDate?.ToString("dd/MM/yyyy HH:mm") ?? "N/A";
                        worksheet.Cells[i + 2, 16].Value = ticket.ResolvedByEmployeeID?.ToString() ?? "N/A";
                        worksheet.Cells[i + 2, 17].Value = ticket.ResolutionComment;
                    }

                    worksheet.Cells.AutoFitColumns();
                    var stream = new MemoryStream(package.GetAsByteArray());
                    return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Tickets.xlsx");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ExportToExcel: {ex.Message}");
                TempData["Error"] = "Error occurred while exporting to Excel.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: ServiceTrackers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ServiceTrackers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EmployeeID,EMP_NAME,PHONE,DEPARTMENT,BRANCH,MAILID,ProblemType,SubCategory,Description")] ServiceTracker serviceTracker, IFormFile file, string IsManualEmployeeID)
        {
            Console.WriteLine($"Create action called. EmployeeID={serviceTracker.EmployeeID}, IsManualEmployeeID={IsManualEmployeeID}");

            ModelState.Remove("Description");
            if (file == null || file.Length == 0)
            {
                ModelState.Remove("File");
            }

            // Parse IsManualEmployeeID as boolean
            bool isManual = IsManualEmployeeID?.ToLower() == "true";

            // Validate EmployeeID format
            if (!Regex.IsMatch(serviceTracker.EmployeeID ?? "", @"^\d{6}$"))
            {
                ModelState.AddModelError("EmployeeID", "Employee ID must be exactly 6 digits.");
            }

            var createdByEmployeeID = HttpContext.Session.GetInt32("EmployeeID");
            if (!createdByEmployeeID.HasValue)
            {
                Console.WriteLine("Session EmployeeID is null.");
                TempData["Error"] = "User session expired. Please log in again.";
                return View(serviceTracker);
            }

            var creatorExists = await _context.Employees.AnyAsync(e => e.EmployeeID == createdByEmployeeID.Value);
            if (!creatorExists)
            {
                Console.WriteLine($"CreatedByEmployeeID {createdByEmployeeID.Value} not found in Employees.");
                TempData["Error"] = "Invalid session user. Please log in with a valid account.";
                return View(serviceTracker);
            }

            if (!isManual)
            {
                var employeeExists = await _context.EmpMasters.AnyAsync(e => e.EMP_CODE == serviceTracker.EmployeeID);
                if (!employeeExists)
                {
                    Console.WriteLine($"EmployeeID {serviceTracker.EmployeeID} not found in EmpMasters.");
                    TempData["Error"] = "Invalid Employee ID. Please select a valid employee from the list.";
                    return View(serviceTracker);
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    serviceTracker.CreatedByEmployeeID = createdByEmployeeID.Value;
                    serviceTracker.SubmissionDate = DateTime.Now;

                    if (file != null && file.Length > 0)
                    {
                        try
                        {
                            using (var memoryStream = new MemoryStream())
                            {
                                await file.CopyToAsync(memoryStream);
                                serviceTracker.FileData = memoryStream.ToArray();
                                serviceTracker.FileName = file.FileName;
                            }
                            Console.WriteLine($"File stored: {serviceTracker.FileName}, Size: {serviceTracker.FileData.Length} bytes");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"File upload error: {ex.Message}");
                            TempData["Error"] = "Failed to store file. Please try again or skip the file upload.";
                            return View(serviceTracker);
                        }
                    }

                    _context.Add(serviceTracker);
                    await _context.SaveChangesAsync();
                    Console.WriteLine($"Ticket saved: TicketID={serviceTracker.TicketID}");
                    TempData["Success"] = $"Ticket {serviceTracker.TicketID} created successfully!";
                    TempData["TicketID"] = serviceTracker.TicketID;
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error saving ticket: {ex.Message}, Inner: {ex.InnerException?.Message}");
                    TempData["Error"] = $"An error occurred: {ex.InnerException?.Message ?? ex.Message}";
                    return View(serviceTracker);
                }
            }

            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
            Console.WriteLine("ModelState Errors: " + string.Join(", ", errors));
            TempData["Error"] = "Please correct the errors in the form: " + string.Join(", ", errors);
            return View(serviceTracker);
        }

        // GET: ServiceTrackers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var serviceTracker = await _context.ServiceTrackers.FindAsync(id);
            if (serviceTracker == null) return NotFound();

            return View(serviceTracker);
        }

        // POST: ServiceTrackers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TicketID,EmployeeID,EMP_NAME,PHONE,DEPARTMENT,BRANCH,MAILID,ProblemType,SubCategory,Description,FileData,FileName")] ServiceTracker serviceTracker, IFormFile file, bool removeFile)
        {
            if (id != serviceTracker.TicketID)
            {
                Console.WriteLine($"Edit action: TicketID mismatch. Expected {id}, received {serviceTracker.TicketID}");
                return NotFound();
            }

            ModelState.Remove("Description");
            if (file == null || file.Length == 0)
            {
                ModelState.Remove("File");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var currentEmployeeId = HttpContext.Session.GetInt32("EmployeeID");
                    if (!currentEmployeeId.HasValue)
                    {
                        Console.WriteLine("Edit action: Session EmployeeID is null.");
                        TempData["Error"] = "User session expired. Please log in again.";
                        return View(serviceTracker);
                    }

                    var existingTracker = await _context.ServiceTrackers.AsNoTracking().FirstOrDefaultAsync(t => t.TicketID == id);
                    if (existingTracker == null)
                    {
                        Console.WriteLine($"Edit action: TicketID {id} not found.");
                        return NotFound();
                    }

                    // Preserve fields that shouldn't be updated via Edit
                    serviceTracker.CreatedByEmployeeID = existingTracker.CreatedByEmployeeID;
                    serviceTracker.SubmissionDate = existingTracker.SubmissionDate;
                    serviceTracker.Hold = existingTracker.Hold;
                    serviceTracker.Resolved = existingTracker.Resolved;
                    serviceTracker.HoldDate = existingTracker.HoldDate;
                    serviceTracker.ResolvedDate = existingTracker.ResolvedDate;
                    serviceTracker.ResolvedByEmployeeID = existingTracker.ResolvedByEmployeeID;
                    serviceTracker.ResolutionComment = existingTracker.ResolutionComment;

                    // Handle file updates
                    if (removeFile && existingTracker.FileData != null)
                    {
                        serviceTracker.FileData = null;
                        serviceTracker.FileName = null;
                        Console.WriteLine($"Edit action: File removed for TicketID {id}.");
                    }
                    else if (file != null && file.Length > 0)
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            await file.CopyToAsync(memoryStream);
                            serviceTracker.FileData = memoryStream.ToArray();
                            serviceTracker.FileName = file.FileName;
                            Console.WriteLine($"Edit action: File updated for TicketID {id}, FileName: {serviceTracker.FileName}, Size: {serviceTracker.FileData.Length} bytes");
                        }
                    }
                    else
                    {
                        // Preserve existing file
                        serviceTracker.FileData = existingTracker.FileData;
                        serviceTracker.FileName = existingTracker.FileName;
                    }

                    _context.Update(serviceTracker);
                    await _context.SaveChangesAsync();
                    Console.WriteLine($"Edit action: TicketID {id} updated successfully.");
                    TempData["SuccessMessage"] = "Ticket updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    Console.WriteLine($"Edit action: Concurrency error for TicketID {id}: {ex.Message}");
                    if (!ServiceTrackerExists(serviceTracker.TicketID))
                    {
                        return NotFound();
                    }
                    throw;
                }
                catch (DbUpdateException ex)
                {
                    Console.WriteLine($"Edit action: Database error for TicketID {id}: {ex.Message}");
                    if (ex.InnerException != null)
                    {
                        Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
                    }
                    TempData["Error"] = $"Database error: {ex.InnerException?.Message ?? ex.Message}";
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Edit action: Unexpected error for TicketID {id}: {ex.Message}");
                    if (ex.InnerException != null)
                    {
                        Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
                    }
                    TempData["Error"] = $"An unexpected error occurred: {ex.Message}";
                }
            }
            else
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                Console.WriteLine($"Edit action: ModelState invalid for TicketID {id}. Errors: {string.Join(", ", errors)}");
                TempData["Error"] = "Please correct the errors in the form: " + string.Join(", ", errors);
            }

            return View(serviceTracker);
        }

        // GET: ServiceTrackers/UpdateStatus/5?currentStatus=Pending
        public async Task<IActionResult> UpdateStatus(int ticketId, string currentStatus)
        {
            try
            {
                var ticket = await _context.ServiceTrackers.FindAsync(ticketId);
                if (ticket == null)
                {
                    Console.WriteLine($"UpdateStatus GET action: TicketID {ticketId} not found.");
                    TempData["Error"] = "Ticket not found.";
                    return RedirectToAction(nameof(Index));
                }

                var currentEmployeeId = HttpContext.Session.GetInt32("EmployeeID");
                if (!currentEmployeeId.HasValue)
                {
                    Console.WriteLine($"UpdateStatus GET action: Session EmployeeID is null for TicketID {ticketId}.");
                    TempData["Error"] = "User session expired. Please log in again.";
                    return RedirectToAction(nameof(Index));
                }

                ViewBag.TicketId = ticketId;
                ViewBag.CurrentStatus = currentStatus;
                Console.WriteLine($"UpdateStatus GET action: Rendering page for TicketID {ticketId}, CurrentStatus: {currentStatus}");
                return View();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UpdateStatus GET action: Error for TicketID {ticketId}: {ex.Message}");
                TempData["Error"] = $"Error loading update status page: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: ServiceTrackers/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int ticketId, string status, string resolutionComment)
        {
            try
            {
                var currentEmployeeId = HttpContext.Session.GetInt32("EmployeeID");
                if (!currentEmployeeId.HasValue)
                {
                    Console.WriteLine($"UpdateStatus POST action: Session EmployeeID is null for TicketID {ticketId}.");
                    TempData["Error"] = "User session expired. Please log in again.";
                    return RedirectToAction(nameof(Index));
                }

                var ticket = await _context.ServiceTrackers.FindAsync(ticketId);
                if (ticket == null)
                {
                    Console.WriteLine($"UpdateStatus POST action: TicketID {ticketId} not found.");
                    TempData["Error"] = "Ticket not found.";
                    return RedirectToAction(nameof(Index));
                }

                // Update status and comment
                if (status == "Resolved")
                {
                    ticket.Resolved = 'Y';
                    ticket.Hold = 'N';
                    ticket.ResolvedDate = DateTime.Now;
                    ticket.ResolvedByEmployeeID = currentEmployeeId.Value;
                    ticket.HoldDate = null;
                    ticket.ResolutionComment = string.IsNullOrEmpty(resolutionComment) ? null : resolutionComment;
                    Console.WriteLine($"UpdateStatus POST action: TicketID {ticketId} marked as Resolved by EmployeeID {currentEmployeeId.Value}, Comment: {resolutionComment ?? "None"}");
                    TempData["StatusChanged"] = "Resolved";
                }
                else if (status == "Hold")
                {
                    ticket.Hold = 'Y';
                    ticket.Resolved = 'N';
                    ticket.HoldDate = DateTime.Now;
                    ticket.ResolvedDate = null;
                    ticket.ResolvedByEmployeeID = null;
                    ticket.ResolutionComment = string.IsNullOrEmpty(resolutionComment) ? null : resolutionComment;
                    Console.WriteLine($"UpdateStatus POST action: TicketID {ticketId} marked as On Hold, Comment: {resolutionComment ?? "None"}");
                    TempData["StatusChanged"] = "Hold";
                }
                else if (status == "Pending")
                {
                    ticket.Hold = 'N';
                    ticket.Resolved = 'N';
                    ticket.HoldDate = null;
                    ticket.ResolvedDate = null;
                    ticket.ResolvedByEmployeeID = null;
                    ticket.ResolutionComment = string.IsNullOrEmpty(resolutionComment) ? null : resolutionComment;
                    Console.WriteLine($"UpdateStatus POST action: TicketID {ticketId} marked as Pending, Comment: {resolutionComment ?? "None"}");
                    TempData["StatusChanged"] = "Pending";
                }
                else
                {
                    Console.WriteLine($"UpdateStatus POST action: Invalid status {status} for TicketID {ticketId}.");
                    TempData["Error"] = "Invalid status.";
                    TempData["StatusChanged"] = null;
                    return RedirectToAction(nameof(UpdateStatus), new { ticketId, currentStatus = status });
                }

                _context.Update(ticket);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Ticket {ticketId} updated to {status}.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UpdateStatus POST action: Error for TicketID {ticketId}: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
                }
                TempData["Error"] = $"Error updating ticket: {ex.Message}";
                TempData["StatusChanged"] = null;
                return RedirectToAction(nameof(UpdateStatus), new { ticketId, currentStatus = status });
            }
        }

        // GET: API endpoint for employee search
        [HttpGet]
        public async Task<IActionResult> SearchEmployees(string term)
        {
            var employees = await _context.EmpMasters
                .AsNoTracking()
                .Where(e => e.EMP_CODE.Contains(term) || e.EMP_NAME.Contains(term))
                .Select(e => new
                {
                    id = e.EMP_CODE,
                    text = $"{e.EMP_CODE} - {e.EMP_NAME}",
                    emp_name = e.EMP_NAME,
                    phone = e.PHONE,
                    department = e.DEPARTMENT,
                    branch = e.BRANCH,
                    mailid = e.MAILID
                })
                .Take(10)
                .ToListAsync();

            return Json(new { results = employees });
        }

        private bool ServiceTrackerExists(int id)
        {
            return _context.ServiceTrackers.Any(e => e.TicketID == id);
        }

        // GET: ServiceTrackers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var serviceTracker = await _context.ServiceTrackers.FindAsync(id);
            if (serviceTracker == null) return NotFound();

            return View(serviceTracker);
        }

        // GET: ServiceTrackers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var serviceTracker = await _context.ServiceTrackers.FindAsync(id);
            if (serviceTracker == null) return NotFound();

            return View(serviceTracker);
        }

        // POST: ServiceTrackers/Delete/5
        // POST: ServiceTrackers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var tracker = await _context.ServiceTrackers.FindAsync(id);
                if (tracker == null)
                {
                    Console.WriteLine($"DeleteConfirmed action: TicketID {id} not found.");
                    return Json(new { success = false, message = "Ticket not found." });
                }

                _context.ServiceTrackers.Remove(tracker);
                await _context.SaveChangesAsync();
                Console.WriteLine($"DeleteConfirmed action: TicketID {id} deleted successfully.");
                TempData["SuccessMessage"] = "Ticket deleted successfully!";
                return Json(new { success = true, message = "Ticket deleted successfully!" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DeleteConfirmed action: Error deleting TicketID {id}: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
                }
                return Json(new { success = false, message = $"Error deleting ticket: {ex.InnerException?.Message ?? ex.Message}" });
            }
        }

        // GET: ServiceTrackers/DownloadFile/5
        public IActionResult DownloadFile(int id)
        {
            var tracker = _context.ServiceTrackers.Find(id);
            if (tracker == null || tracker.FileData == null || string.IsNullOrEmpty(tracker.FileName))
            {
                return NotFound("File not found.");
            }

            return File(tracker.FileData, "application/octet-stream", tracker.FileName);
        }
    }
}