using SQLite;

namespace TareasAcademicas.Models;

public class Tarea
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public DateTime FechaEntrega { get; set; } = DateTime.Today.AddDays(7);

    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    public bool Completada { get; set; } = false;

    [Ignore]
    public string EstadoTexto => Completada ? "✅ Completada" : "⏳ Pendiente";

    [Ignore]
    public string FechaEntregaFormateada => FechaEntrega.ToString("yyyy-MM-dd");

    [Ignore]
    public string FechaCreacionFormateada => FechaCreacion.ToString("yyyy-MM-dd HH:mm");

    [Ignore]
    public bool EsPrimeroDeSeccion { get; set; } = false;

    [Ignore]
    public Color ColorProximidad
    {
        get
        {
            if (Completada) return Colors.Gray;
            var dias = (FechaEntrega - DateTime.Today).TotalDays;
            if (dias <= 1) return Color.FromArgb("#F44336");
            if (dias <= 3) return Color.FromArgb("#FF9800");
            return Color.FromArgb("#4CAF50");
        }
    }

    [Ignore]
    public string Seccion
    {
        get
        {
            if (Completada) return "✅ Completadas";
            var dias = (FechaEntrega.Date - DateTime.Today).TotalDays;
            if (dias <= 0) return "🔴 Vence hoy o vencida";
            if (dias <= 7) return "🟡 Esta semana";
            return "🟢 Más adelante";
        }
    }

    [Ignore]
    public int OrdenSeccion
    {
        get
        {
            if (Completada) return 99;
            var dias = (FechaEntrega.Date - DateTime.Today).TotalDays;
            if (dias <= 0) return 0;
            if (dias <= 7) return 1;
            return 2;
        }
    }
}