using System.Text;
using FluentValidation;
using LibrarySystem.Api.DTO.Request;
using LibrarySystem.Api.Middleware;
using LibrarySystem.Api.Services;
using LibrarySystem.Api.Validators;
using LibrarySystem.Application.Commands;
using LibrarySystem.Application.Models.Loan;
using LibrarySystem.Domain.Interfaces;
using LibrarySystem.Infrastructure.Persistance;
using LibrarySystem.Infrastructure.Repository;
using LibrarySystem.Infrastructure.UOW;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Database provider selection. Default = Sqlite (file in <solution-root>/Database/).
        // To use SQL Server / LocalDB instead, set "DatabaseProvider": "SqlServer" in appsettings.json
        // and provide a valid ConnectionStrings:DefaultConnection value.
        var provider = builder.Configuration.GetValue<string>("DatabaseProvider") ?? "Sqlite";
        if (provider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
        {
            builder.Services.AddDbContext<LibrarySystemContext>(option =>
                option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
        }
        else
        {
            var dbDirectory = Path.Combine(builder.Environment.ContentRootPath, "..", "Database");
            Directory.CreateDirectory(dbDirectory);
            var dbPath = Path.GetFullPath(Path.Combine(dbDirectory, "LibrarySystem.db"));
            builder.Services.AddDbContext<LibrarySystemContext>(option => option.UseSqlite($"Data Source={dbPath}"));
        }

        builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<CreateLoanCommand>());

        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
        builder.Services.AddScoped<ILoanRepository, LoanRepository>();
        builder.Services.AddScoped<IBookRepository, BookRepository>();
        builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
        builder.Services.AddScoped<IFineRepository, FineRepository>();
        builder.Services.AddScoped<IMemberRepository, MemberRepository>();
        builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        // JWT authentication
        var jwtKey = builder.Configuration["Jwt:Key"]!;
        var jwtIssuer = builder.Configuration["Jwt:Issuer"]!;
        var jwtAudience = builder.Configuration["Jwt:Audience"]!;

        builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtIssuer,
                    ValidAudience = jwtAudience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
                };
            });
        builder.Services.AddAuthorization();

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "LibrarySystem API", Version = "v1" });

            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Paste ONLY the JWT (no 'Bearer ' prefix). Swagger will add it for you."
            });

            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                    },
                    Array.Empty<string>()
                }
            });
        });

        // FluentValidation - Loan validators
        builder.Services.AddScoped<IValidator<CreateLoanDto>, LoanValidator>();
        builder.Services.AddScoped<IValidator<UpdateLoanDto>, UpdateLoanValidator>();
        builder.Services.AddScoped<IValidator<LoanItemRequestModel>, LoanItemValidator>();

        // FluentValidation - Category validators
        builder.Services.AddScoped<IValidator<CreateCategoryDto>, CreateCategoryValidator>();
        builder.Services.AddScoped<IValidator<UpdateCategoryDto>, UpdateCategoryValidator>();

        // FluentValidation - Book validators
        builder.Services.AddScoped<IValidator<CreateBookDto>, CreateBookValidator>();
        builder.Services.AddScoped<IValidator<UpdateBookDto>, UpdateBookValidator>();

        // FluentValidation - Member validators
        builder.Services.AddScoped<IValidator<CreateMemberDto>, CreateMemberValidator>();
        builder.Services.AddScoped<IValidator<UpdateMemberDto>, UpdateMemberValidator>();

        // FluentValidation - Fine validators
        builder.Services.AddScoped<IValidator<CreateFineDto>, CreateFineValidator>();
        builder.Services.AddScoped<IValidator<UpdateFineDto>, UpdateFineValidator>();

        var app = builder.Build();

        // Global error handling — must be first so it wraps everything that follows.
        app.UseMiddleware<ExceptionHandlingMiddleware>();

        // Configure the HTTP request pipeline.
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
    }
}
