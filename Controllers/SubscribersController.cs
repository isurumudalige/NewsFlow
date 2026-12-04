using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewsFlow.Data;
using NewsFlow.Models;
using NewsFlow.Services;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
namespace NewsFlow.Controllers
{
    public class SubscribersController : Controller
    {
        private readonly ApplicationDbContext _context;
        public SubscribersController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Subscribe(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !new EmailAddressAttribute().IsValid(email))
            {
                TempData["Error"] = "Please enter avlid email address.";
                return RedirectToAction("Index", "Home");
            }
            email = email.Trim().ToLowerInvariant();
            var existing = await _context.Subscribers.FirstOrDefaultAsync(s => s.Email == email);
            if (existing is { IsConfirmed: true })
            {
                TempData["Message"] = "This email is already subscribed.";
                return RedirectToAction("Index", "Home");
            }

            var subscriber = existing ?? new Subscriber { Email = email };
            subscriber.ConfirmationToken = TokenGenerator.Generate();
            subscriber.TokenCreatedAt = DateTime.UtcNow;

            if (existing is null)
                _context.Subscribers.Add(subscriber);

            await _context.SaveChangesAsync();



            TempData["Message"] = "Thanks! Check your inbox to confirm your email.";
            return RedirectToAction("Index", "Home");
        }
        [HttpGet]
        public async Task<IActionResult> Confirm(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return ConfirmResult(false, "This confirmation link is not valid.");

            var subscriber = await _context.Subscribers
                .FirstOrDefaultAsync(s => s.ConfirmationToken == token);

            if (subscriber == null)
                return ConfirmResult(false, "This confirmation link is not valid.");

            if (subscriber.IsConfirmed)
                return ConfirmResult(true, "Your email is already confirmed.");

            if (subscriber.TokenCreatedAt < DateTime.UtcNow.AddHours(-24))
                return ConfirmResult(false, "This confirmation link has expired.");

            subscriber.IsConfirmed = true;
            subscriber.ConfirmedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return ConfirmResult(true, "Thank you, your email is confirmed.");
        }
        private IActionResult ConfirmResult(bool success, string message)
        {
            ViewBag.Success = success;
            ViewBag.Message = message;
            return View("Confirm");
        }
    }
    }
    

