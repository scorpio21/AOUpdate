using System;
using System.Net;
using AOUpdate.Core;
using Xunit;
using Op = AOUpdate.Core.GitHubMaintenancePolicy.Operacion;

public class GitHubMaintenancePolicyTests
{
    [Theory]
    [InlineData(Op.ConsultarActions, "Actions", "Read", false)]
    [InlineData(Op.BorrarEjecucion, "Actions", "Write", true)]
    [InlineData(Op.BorrarLogs, "Actions", "Write", true)]
    [InlineData(Op.ConsultarReleases, "Contents", "Read", false)]
    [InlineData(Op.ConsultarTags, "Contents", "Read", false)]
    [InlineData(Op.BorrarRelease, "Contents", "Write", true)]
    [InlineData(Op.BorrarTag, "Contents", "Write", true)]
    public void PermisoMinimo(Op operacion, string permiso, string nivel, bool destructiva)
    {
        var requisito = GitHubMaintenancePolicy.Obtener(operacion);
        Assert.Equal(permiso, requisito.Permiso);
        Assert.Equal(nivel, requisito.Nivel);
        Assert.Equal(destructiva, requisito.Destructiva);
    }

    [Fact] public void RechazaOperacionDesconocida() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => GitHubMaintenancePolicy.Obtener((Op)999));

    [Theory]
    [InlineData(401, "credencial")]
    [InlineData(403, "permisos")]
    [InlineData(404, "no accesible")]
    [InlineData(409, "Actualiza")]
    [InlineData(422, "Revisa")]
    [InlineData(429, "límite")]
    [InlineData(500, "no confirmado")]
    public void DiagnosticoSeguro(int estado, string fragmento)
    {
        var mensaje = GitHubMaintenancePolicy.Diagnosticar((HttpStatusCode)estado);
        Assert.Contains($"HTTP {estado}", mensaje);
        Assert.Contains(fragmento, mensaje);
    }

    [Fact] public void TokenQueCruzaLimiteNoSeExpone()
    {
        const string token = "ghp_SECRETO_DE_PRUEBA_123456789";
        string json = System.Text.Json.JsonSerializer.Serialize(new { message = new string('x', 335) + token });
        var mensaje = ReviewHttpError.Formatear(HttpStatusCode.Forbidden, false, json, token);
        Assert.DoesNotContain("ghp_", mensaje);
        Assert.Contains("[token oculto]", mensaje);
    }
}
