using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QRProject.ErrorDescriber;
using QRProject.Models;
using QRProject.OptionModels;
using QRProject.Seeds;
using QRProject.Services;
using QRProject.Settings;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
EncryptionHelper.Configuration = builder.Configuration;
builder.Services.Configure<EncryptionSettings>(builder.Configuration.GetSection("EncryptionSettings"));

builder.Services.AddScoped<EmailService>();
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("connection"));
});
builder.Services.AddIdentity<AppUser, AppRole>(opt =>
{
    opt.User.RequireUniqueEmail = true;
    opt.Password.RequiredLength = 10;
    opt.Password.RequireDigit = true;
    opt.Password.RequireLowercase = true;
    opt.Password.RequireUppercase = true;

}).AddEntityFrameworkStores<AppDbContext>()
.AddErrorDescriber<ErrorDescriber>().AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(opt =>
{
    var cookieBuilder=new CookieBuilder();
    cookieBuilder.Name = "SHGMQRProject";
    opt.LoginPath = new PathString("/Admin/Member/Signin");
    opt.LogoutPath = new PathString("/Admin/Member/Logout");
    opt.AccessDeniedPath = new PathString("/Admin/Member/AccessDenied");
    opt.Cookie= cookieBuilder;
    opt.ExpireTimeSpan = TimeSpan.FromDays(30);
});


var app = builder.Build();

using (var scope=app.Services.CreateScope())
{
    var roleManager=scope.ServiceProvider.GetRequiredService<RoleManager<AppRole>>();
    await PermissionSeed.Seed(roleManager);
}
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

using var scope2 = app.Services.CreateScope();
var service = scope2.ServiceProvider;
var context = service.GetRequiredService<AppDbContext>();
var userManager = service.GetRequiredService<UserManager<AppUser>>();
//await context.Database.MigrateAsync();
if (!await context.Users.AnyAsync())
{
    var user = new AppUser()
    {
        UserName = "test",
        NameSurname = "test",
        Email = "test@gmail.com",
        CreatedTime = DateTime.Now,
        CreatedPerson="Sistem",
        
       
    };
    var result=await userManager.CreateAsync(user, "Ramazan123.");

    if(result.Succeeded)
    {
        await userManager.AddToRoleAsync(user, "SuperAdmin");
    }

    await context.SaveChangesAsync();
    

}


app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseWebSockets();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Participant}/{action=ParticipantList}/{id?}"
    );

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
