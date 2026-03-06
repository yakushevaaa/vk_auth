using System.Text;
using VkAuth.Options;
using VkAuth.Services;

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

var builder = WebApplication.CreateBuilder(args);

// Добавляем контроллеры
builder.Services.AddControllers();

// Настройки VkId
builder.Services.Configure<VkIdOptions>(builder.Configuration.GetSection("VkId"));

// HttpClient для VK ID
builder.Services.AddHttpClient<IVkIdAuthService, VkIdAuthService>();

// Swagger для удобного тестирования
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

// Отдаём статику и по умолчанию index.html из wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

app.Run();

