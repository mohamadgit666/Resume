using Resume.Presentation.Api.Extensions;
 

var builder = WebApplication.CreateBuilder(args);
 

// اضافه کردن سرویس‌ها
builder.Services.AddApiServices(builder.Configuration);

var app = builder.Build();

// استفاده از تنظیمات اپلیکیشن
app.UseApiConfiguration(app.Environment);

app.Run();
