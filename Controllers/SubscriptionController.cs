using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NewsFlow.Data;
using NewsFlow.Models;
using Stripe;
using Stripe.Checkout;
using System.Security.Cryptography;
using Subscription = NewsFlow.Models.Subscription;


namespace NewsFlow.Controllers
{
    [Authorize]
    public class SubscriptionController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _emailSender;


        public SubscriptionController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IConfiguration configuration, IEmailSender emailSender)
        {
            _context = context;
            _userManager = userManager;
            _configuration = configuration;
            _emailSender = emailSender;
        }
        public async Task<IActionResult> Index()
        {
            var plans = await _context.SubscriptionTypes.ToListAsync();

            var user = await _userManager.GetUserAsync(User);

            if (user != null)
            {
                var subscription = await _context.Subscriptions
                    .FirstOrDefaultAsync(s =>
                        s.UserId == user.Id &&
                        s.PaymentComplete &&
                        s.Expires > DateTime.UtcNow);

                ViewBag.CurrentPlanId = subscription?.SubscriptionTypeId;
            }

            return View(plans);
        }

        //public async Task<IActionResult> Subscribe(int id)
        //{
        //    var plan = await _context.SubscriptionTypes
        //        .FindAsync(id);

        //    if (plan == null)
        //        return NotFound();

        //    var user = await _userManager.GetUserAsync(User);

        //    if (user == null)
        //        return Redirect("/Identity/Account/Login");

        //    var existingSubscription = await _context.Subscriptions
        //        .FirstOrDefaultAsync(s => s.UserId == user.Id);

        //    if (existingSubscription != null)
        //    {
        //        existingSubscription.SubscriptionTypeId = plan.Id;
        //        existingSubscription.Price = plan.Price;
        //        existingSubscription.Created = DateTime.UtcNow;
        //        existingSubscription.Expires = DateTime.UtcNow.AddMonths(1);
        //        existingSubscription.PaymentComplete = true;
        //        existingSubscription.IsCancelled = false;

        //        await _context.SaveChangesAsync();

        //        return RedirectToAction(nameof(MySubscription));
        //    }

        //    var subscription = new NewsFlow.Models.Subscription
        //    {
        //        UserId = user.Id,
        //        SubscriptionTypeId = plan.Id,
        //        Price = plan.Price,
        //        Created = DateTime.UtcNow,
        //        Expires = DateTime.UtcNow.AddMonths(1),
        //        PaymentComplete = true,
        //        IsCancelled = false
        //    };

        //    _context.Subscriptions.Add(subscription);

        //    await _context.SaveChangesAsync();

        //    return RedirectToAction(nameof(MySubscription));
        //}
        public async Task<IActionResult> MySubscription()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Redirect("/Identity/Account/Login");
            }

            

            var subscription = await _context.Subscriptions
                .Include(s => s.SubscriptionType)
                .FirstOrDefaultAsync(s =>
                    s.UserId == user.Id &&
                    s.PaymentComplete &&
                    
                    s.Expires > DateTime.UtcNow);

            return View(subscription);
        }
       
        public async Task<IActionResult> CancelSubscription(int id)
        {
            var subscription = await _context.Subscriptions
                .FirstOrDefaultAsync(s => s.Id == id);

            if (subscription == null)
                return NotFound();

            subscription.IsCancelled = true;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MySubscription));
        }
        //public async Task<IActionResult> UpgradeSubscription(int id)
        //{
        //    var user = await _userManager.GetUserAsync(User);

        //    if (user == null)
        //        return Redirect("/Identity/Account/Login");

        //    var plan = await _context.SubscriptionTypes
        //        .FindAsync(id);

        //    if (plan == null)
        //        return NotFound();

        //    var subscription = await _context.Subscriptions
        //        .FirstOrDefaultAsync(s =>
        //            s.UserId == user.Id);

        //    if (subscription == null)
        //        return NotFound();

        //    subscription.SubscriptionTypeId = plan.Id;
        //    subscription.Price = plan.Price;
        //    subscription.IsCancelled = false;
        //    subscription.Expires = DateTime.UtcNow.AddMonths(1);

        //    await _context.SaveChangesAsync();
        //    _context.SubscriptionHistories.Add(
        //    new SubscriptionHistory
        //    {
        //        UserId = user.Id,
        //        PlanName = plan.TypeName,
        //        Price = plan.Price,
        //        Action = "Upgraded",
        //        ActionDate = DateTime.UtcNow
        //    });

        //    await _context.SaveChangesAsync();

        //    return RedirectToAction(nameof(MySubscription));
        //}
        public async Task<IActionResult> UpgradeSubscription(int id)
        {
            return RedirectToAction(nameof(Checkout), new
            {
                id,
                actionType = "upgrade"
            });
        }
        public async Task<IActionResult> Checkout(int id, string actionType = "subscribe")
        {
            var plan = await _context.SubscriptionTypes
                .FindAsync(id);

            if (plan == null)
                return NotFound();

            var domain = $"{Request.Scheme}://{Request.Host}";

            var options = new SessionCreateOptions
            {
                SuccessUrl =
                $"{domain}/Subscription/Success?planId={plan.Id}&actionType={actionType}",


                CancelUrl =
                $"{domain}/Subscription/Index",

                Mode = "payment",

                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        Quantity = 1,

                        PriceData =
                        new SessionLineItemPriceDataOptions
                        {
                            Currency = "sek",

                            UnitAmount =
                            (long)(plan.Price * 100),

                            ProductData =
                            new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = plan.TypeName,
                                TaxCode = "txcd_10103001"
                            }
                        }
                    }
                }
            };

            try
            {
                var service = new SessionService();

                var session = service.Create(options);

                return Redirect(session.Url);
            }
            catch (Exception ex)
            {
                return Content(ex.ToString());
            }
        }
        public async Task<IActionResult> Success(
                int planId,
                string actionType = "subscribe")
        {
            var user = await _userManager.GetUserAsync(User);

            var plan = await _context.SubscriptionTypes
                .FindAsync(planId);

            if (user == null || plan == null)
                return RedirectToAction(nameof(Index));

            var subscription = await _context.Subscriptions
                .FirstOrDefaultAsync(s =>
                    s.UserId == user.Id);

            if (subscription == null)
            {
                subscription = new Subscription
                {
                    UserId = user.Id
                };

                _context.Subscriptions.Add(subscription);
            }

            subscription.SubscriptionTypeId = plan.Id;
            subscription.Price = plan.Price;
            subscription.Created = DateTime.UtcNow;
            subscription.Expires = DateTime.UtcNow.AddMonths(1);
            subscription.PaymentComplete = true;
            subscription.IsCancelled = false;
            subscription.ExpiryNotificationSentAt = null;
            await _context.SaveChangesAsync();

            _context.SubscriptionHistories.Add(
                new SubscriptionHistory
                {
                    UserId = user.Id,
                    PlanName = plan.TypeName,
                    Price = plan.Price,
                    Action = actionType == "upgrade"
                                ? "Upgraded"
                                : "Subscribed",
                    ActionDate = DateTime.UtcNow
                });
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MySubscription));
        }
        public IActionResult UnsubscribeStep1()
        {
            return View();
        }

        public IActionResult UnsubscribeStep2()
        {
            return View();
        }

        public IActionResult UnsubscribeStep3()
        {
            return View();
        }

        public IActionResult UnsubscribeStep4()
        {
            return View();
        }

        public IActionResult UnsubscribeStep5()
        {
            return View();
        }

        public IActionResult UnsubscribeStep6()
        {
            return View();
        }

        public IActionResult UnsubscribeFinal()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CompleteUnsubscribe(string answer)
        {
            if (answer != "I survived NewsFlow")
            {
                TempData["Error"] =
                    "Psychological evaluation failed. Please try again.";

                return RedirectToAction(nameof(UnsubscribeFinal));
            }

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction(nameof(MySubscription));

            var email = user.Email!.Trim().ToLowerInvariant();

            var subscriber = await _context.Subscribers
                .FirstOrDefaultAsync(s => s.Email == email);

            if (subscriber != null)
            {
                _context.Subscribers.Remove(subscriber);
            }

           var subscriptions = await _context.Subscriptions
                .Include(s => s.SubscriptionType)
                .Where(s =>
                    s.UserId == user.Id &&
                    !s.IsCancelled &&
                    s.PaymentComplete &&
                    s.Expires > DateTime.UtcNow)
                .ToListAsync();

            foreach (var subscription in subscriptions)
            {
                subscription.IsCancelled = true;

                _context.SubscriptionHistories.Add(
                    new SubscriptionHistory
                    {
                        UserId = user.Id,
                        PlanName = subscription.SubscriptionType.TypeName,
                        Price = subscription.Price,
                        Action = "Cancelled",
                        ActionDate = DateTime.UtcNow
                    });
            }

            await _context.SaveChangesAsync();
            
            return RedirectToAction(nameof(UnsubscribeSuccess));
        }

        public IActionResult UnsubscribeSuccess()
        {
            return View();
        }
        public IActionResult UnsubscribeRobotCheck()
        {
            return View();
        }
        public async Task<IActionResult> History()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Redirect("/Identity/Account/Login");

            var history = await _context.SubscriptionHistories
                .Where(h => h.UserId == user.Id)
                .OrderByDescending(h => h.ActionDate)
                .ToListAsync();

            return View(history);
        }
    }
}