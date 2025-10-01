// Program.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using AgenciaTurismo.Data;
using AgenciaTurismo.Services;
using AgenciaTurismo.Models;

var builder = WebApplication.CreateBuilder(args);


// CONFIGURAR SERVIÇOS


// 1. Configurar DbContext com SQL Server
builder.Services.AddDbContext<AgenciaTurismoContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Adicionar Razor Pages
builder.Services.AddRazorPages();

// 3. PARTE 4.12 - Configurar Autenticação com Cookie
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";           // Página de login
        options.LogoutPath = "/Logout";         // Página de logout
        options.AccessDeniedPath = "/AccessDenied"; // Acesso negado
        options.ExpireTimeSpan = TimeSpan.FromHours(2); // Expira em 2h
        options.SlidingExpiration = true;        // Renova automaticamente
    });

// 4. Adicionar Autorização
builder.Services.AddAuthorization();

// 5. Adicionar serviços personalizados
builder.Services.AddSingleton<DelegatesService>();


// CONSTRUIR A APLICAÇÃO


var app = builder.Build();


// PARTE 1.4 - CONFIGURAR SUBSCRIBER DO EVENTO


// Quando o evento CapacityReached for disparado, executar este código
Reserva.CapacityReached += (sender, e) =>
{
    string mensagem = $"ALERTA: Capacidade atingida para o pacote #{e.PacoteTuristicoId}. " +
                     $"Reservas: {e.TotalReservas}/{e.CapacidadeMaxima}";
    DelegatesService.RegistrarOperacao(mensagem);
};


// CONFIGURAR PIPELINE HTTP


// Configurar páginas de erro para produção
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();  // Redirecionar para HTTPS
app.UseStaticFiles();        // Servir arquivos estáticos (CSS, JS, imagens)

app.UseRouting();            // Habilitar roteamento

// PARTE 4.12 - Middlewares de autenticação e autorização
app.UseAuthentication();     // Deve vir ANTES de UseAuthorization
app.UseAuthorization();

app.MapRazorPages();         // Mapear Razor Pages


// CRIAR BANCO DE DADOS AUTOMATICAMENTE


using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AgenciaTurismoContext>();
    try
    {
        // Aplicar migrations pendentes e criar banco se não existir
        context.Database.Migrate();
        Console.WriteLine("✅ Banco de dados criado/atualizado com sucesso!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Erro ao criar/atualizar banco: {ex.Message}");
    }
}


// EXECUTAR A APLICAÇÃO


app.Run();