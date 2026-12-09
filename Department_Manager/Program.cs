using BusinessLogic.Mappers;
using BusinessLogic.Mappers.Interfaces;
using BusinessLogic.Services;
using BusinessLogic.Services.Interfaces;
using Data.Context;
using Data.Context.Interfaces;
using Data.DbContext;
using Department_Manager.Components;
using Entities.UserModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Repositories.Repositories;
using Repositories.Repositories.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

//Add Identity and DataBase connections
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not found.");
builder.Services.AddDbContext<IdentityUserDbContext>(options =>
    options.UseSqlServer(connectionString).UseLazyLoadingProxies());

builder.Services.AddIdentity<DepartmentUser, IdentityRole>()
    .AddEntityFrameworkStores<IdentityUserDbContext>()
    .AddDefaultTokenProviders();

//Register UnitofWork
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

//Register Edit Repositories
builder.Services.AddScoped<IUserEditRepository, UserEditRepository>();
builder.Services.AddScoped<ISocialPostEditRepository, SocialPostEditRepository>();
builder.Services.AddScoped<ISocialPostReactionEditRepository, SocialPostReactionEditRepository>();
builder.Services.AddScoped<ISocialPostReadonlyRepository, SocialPostReadonlyRepository>();
builder.Services.AddScoped<ISocialPostReactionReadonlyRepository, SocialPostReactionReadonlyRepository>();


//Register Services
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<ISocialPostService, SocialPostService>();

//register Mappers
builder.Services.AddScoped<ISocialPostMapper, SocialPostMapper>();
builder.Services.AddScoped<ISocialPostReactionMapper, SocialPostReactionMapper>();
builder.Services.AddScoped<IDepartmentUserMapper, DepartmentUserMapper>();

//Add AddCascadingAuthenticationState
builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
