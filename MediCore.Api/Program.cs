using MediCore.Application.Common.Interfaces;
using MediCore.Application.Features.Authentication.Interfaces;
using MediCore.Application.Features.Authentication.Services;
using MediCore.Application.Features.Billing.Interfaces;
using MediCore.Application.Features.Billing.Services;
using MediCore.Application.Features.Clinical.Interfaces;
using MediCore.Application.Features.Clinical.Services;
using MediCore.Application.Features.Inventory.Interfaces;
using MediCore.Application.Features.Inventory.Services;
using MediCore.Application.Features.IPD.Interfaces;
using MediCore.Application.Features.IPD.Services;
using MediCore.Application.Features.Laboratory.Interfaces;
using MediCore.Application.Features.Laboratory.Services;
using MediCore.Application.Features.OPD.Interfaces;
using MediCore.Application.Features.OPD.Services;
using MediCore.Application.Features.PatientRegistration.Interfaces;
using MediCore.Application.Features.PatientRegistration.Services;
using MediCore.Application.Features.Pharmacy.Interfaces;
using MediCore.Application.Features.Pharmacy.Services;
using MediCore.Application.Features.Radiology.Interfaces;
using MediCore.Application.Features.Radiology.Services;
using MediCore.Application.Features.HR.Interfaces;
using MediCore.Application.Features.HR.Services;
using MediCore.Infrastructure.Auth;
using MediCore.Infrastructure.Persistence.Context;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var jwtKey = builder.Configuration["Jwt:Key"] ?? "MediCoreHMS-SecretKey-2024-SuperSecretKeyForJWT-TokenGeneration-AtLeast32CharsLong";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("MediCoreConnectionString")));

builder.Services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());

builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IJwtService, JwtService>();

builder.Services.AddScoped<IInvoiceService, InvoiceService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();

builder.Services.AddScoped<IClinicalNoteService, ClinicalNoteService>();

builder.Services.AddScoped<IAppointmentService, AppointmentService>();

builder.Services.AddScoped<IAdmissionService, AdmissionService>();

builder.Services.AddScoped<ILabOrderService, LabOrderService>();

builder.Services.AddScoped<IRadiologyOrderService, RadiologyOrderService>();

builder.Services.AddScoped<IDoctorService, DoctorService>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();

builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IStockService, StockService>();

builder.Services.AddScoped<IPrescriptionService, PrescriptionService>();
builder.Services.AddScoped<IMedicineService, MedicineService>();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "MediCore HMS API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme."
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "MediCoreHMS",
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "MediCoreHMSClients",
            ValidateLifetime = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
