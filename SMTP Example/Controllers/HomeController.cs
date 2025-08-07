using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SMTP_Example.Models;
using System.Net;
using System.Net.Mail;

namespace SMTP_Example.Controllers;

public class HomeController : Controller
{
    private readonly SMTPdbContext _context;
    
    public HomeController(SMTPdbContext context) {  
        _context = context; }
    
    //private readonly ILogger<HomeController> _logger;

    //public HomeController(ILogger<HomeController> logger)
    //{
    //    _logger = logger;
    //}

    
    public IActionResult RegisterPage() 
    {
        return View();
    }

    [HttpPost]
    public IActionResult Register(string username, string email, string password) 
    {
        Console.WriteLine($"Gelen veriler: {username}, {email}, {password}");

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(email)
            ) 
        {
            ViewBag.ErrorMessage = "Unsuccessful Register";
            return RedirectToAction("RegisterPage", "Home");
        }
        var existingUser = _context.Users.FirstOrDefault(u => u.Name ==username || u.Email==email);
        if (existingUser != null)
        {
            ViewBag.ErrorMessage = "There is same username or email in data";
            return RedirectToAction("RegisterPage", "Home");
        }

        Random random = new Random();
        string otpCode = random.Next(100000, 999999).ToString();

        SendEmail(email, "Doðrulama Kodu", $"Kayýt iþlemini tamamlamak için doðrulama kodunuz:{otpCode}");

        HttpContext.Session.SetString("username", username);
        HttpContext.Session.SetString("email", email);
        HttpContext.Session.SetString("password", password);
        HttpContext.Session.SetString("otpCode", otpCode);


        return RedirectToAction("VerifyCodePage", "Home");
    }


    public IActionResult LoginPage()
    {
        return View();
    
    }
    [HttpPost]
    public IActionResult Login(string username, string password) 
    {
        var user = _context.Users
            .FirstOrDefault(u => u.Name == username && u.Password == password);
        if (user == null)
        {
            ViewBag.ErrorMessage = "Wrong username or password";
            return RedirectToAction("LoginPage", "Home");
        }
        return RedirectToAction("HomePage","Home");
    }



    public IActionResult VerifyCodePage()
    { 
        return View();
    }

    [HttpPost]
    public IActionResult VerifyCode(string code)
    {
        var sessionOtp = HttpContext.Session.GetString("otpCode");
        if (sessionOtp == code)
        {
            var username = HttpContext.Session.GetString("username");
            var email = HttpContext.Session.GetString("email");
            var password = HttpContext.Session.GetString("password");

            var newUser = new User
            {
                Name = username,
                Email = email,
                Password = password
            };
            _context.Users.Add(newUser);
            _context.SaveChanges();
            return RedirectToAction("LoginPage", "Home");
        }
        else
        {
            return RedirectToAction("RegisterPage", "Home");
        }
    }
   

    private void SendEmail(string toEmail, string subject, string body)
    {
        string fromEmail = "YOUR-EMAÝL-ADDRESS";
        string appPassword = "**** **** **** ****"; // Gmail uygulama þifren

        using (SmtpClient client = new SmtpClient("smtp.gmail.com", 587))
        {
            client.EnableSsl = true;
            client.Credentials = new NetworkCredential(fromEmail, appPassword);

            MailMessage mailMessage = new MailMessage();
            mailMessage.From = new MailAddress(fromEmail);
            mailMessage.To.Add(toEmail);
            mailMessage.Subject = subject;
            mailMessage.Body = body;

            client.Send(mailMessage);
        }
    }

    public IActionResult HomePage()
    {
        return View();

    }
}
