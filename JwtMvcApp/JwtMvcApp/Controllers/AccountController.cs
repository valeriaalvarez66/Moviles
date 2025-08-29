using Microsoft.AspNetCore.Http;
using JwtMvcApp.Models;
using JwtMvcApp.Services;
using Microsoft.AspNetCore.Mvc;
using System;

namespace JwtMvcApp.Controllers;

public class AccountController : Controller
{
    private readonly UserService _userService;
    private readonly TokenService _tokenService;

    public AccountController(UserService userService, TokenService tokenService)
    {
        _userService = userService;
        _tokenService = tokenService;
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (HttpContext.Session.GetString("Expired") == "true")
        {
            TempData["Expired"] = "true";
            HttpContext.Session.Remove("Expired");
        }

        return View();
    }

    [HttpPost]
    public IActionResult Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = _userService.ValidateUser(model.Username, model.Password);
        if (user == null)
        {
            ModelState.AddModelError("", "Credenciales inválidas");
            return View(model);
        }

        var token = _tokenService.GenerateToken(user);
        HttpContext.Response.Cookies.Append("jwt", token, new CookieOptions
        {
            HttpOnly = true,
            Expires = DateTime.UtcNow.AddMinutes(5)
        });

        return RedirectToAction("Index", "Home");
    }

    public IActionResult Logout()
    {
        HttpContext.Response.Cookies.Delete("jwt");
        TempData["Logout"] = "true";
        return RedirectToAction("Login");
    }
}
