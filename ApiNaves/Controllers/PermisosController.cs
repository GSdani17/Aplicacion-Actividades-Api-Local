using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using Dapper;
using ApiNaves.Models;

namespace ApiNaves.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PermisosController : ControllerBase
    {
        private readonly IConfiguration _config;

        public PermisosController(IConfiguration config)
        {
            _config = config;
        }

        // Obtener actividades
        [HttpGet]
        public async Task<IActionResult> GetActividades()
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            var actividades = await connection.QueryAsync<PermisosModel>(
                "SPC05_GestionarPermisosActividadesTemporada",
                new { Opcion = 1 },
                commandType: CommandType.StoredProcedure);

            return Ok(actividades);
        }

        // Aceptar permiso
        [HttpPost("aceptar")]
        public async Task<IActionResult> AceptarPermiso([FromBody] SolicitudPermiso request)
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            await connection.ExecuteAsync(
                "SPC05_GestionarPermisosActividadesTemporada",
                new
                {
                    Opcion = 2,
                    CodEmpleado = request.CodEmpleado,
                    CodLote = request.CodLote,
                    CodAvance = request.CodAvance,
                    CodActividad = request.CodActividad,
                    CodNave = request.CodNave,
                    CodTabla = request.CodTabla,
                    CodJefeNave = request.CodJefeNave,
                    FechaProceso = request.FechaProceso

                },
                commandType: CommandType.StoredProcedure);

            return Ok(new { Mensaje = "Permiso aceptado correctamente" });
        }

        // Rechazar permiso
        [HttpPost("rechazar")]
        public async Task<IActionResult> RechazarPermiso([FromBody] SolicitudPermiso request)
        {
            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            await connection.ExecuteAsync(
                "SPC05_GestionarPermisosActividadesTemporada",
                new
                {
                    Opcion = 3,
                    CodEmpleado = request.CodEmpleado,
                    CodLote = request.CodLote,
                    CodAvance = request.CodAvance,
                    CodActividad = request.CodActividad,
                    CodNave = request.CodNave,
                    CodTabla = request.CodTabla,
                    CodJefeNave = request.CodJefeNave,
                    FechaProceso = request.FechaProceso
                },
                commandType: CommandType.StoredProcedure);

            return Ok(new { Mensaje = "Permiso rechazado correctamente" });
        }

        ///Código de jefe
        [HttpGet("codigo-jefe")]
public async Task<IActionResult> ObtenerCodigoJefe(
    [FromQuery] string usuario
)
{
    using var connection =
        new SqlConnection(
            _config.GetConnectionString("DefaultConnection"));

    string codJefe = await connection.QueryFirstOrDefaultAsync<string>(
        "SPC05_ObtenerCodigoDeJefedeNave",
        new
        {
            vUsuario = usuario
        },
        commandType: CommandType.StoredProcedure
    );

    return Ok(new
    {
        codJefeNave = codJefe
    });
}
        // Obtener lista de actividades por filtros
[HttpGet("lista-actividades")]
public async Task<IActionResult> GetListaActividades(
    [FromQuery] string vCodJefeNave,
    [FromQuery] string vHoraInicioActividad,
    [FromQuery] string vHoraFinalActividad,
    [FromQuery] string? cCodLote = null,
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10
)
{
    using var connection = new SqlConnection(
        _config.GetConnectionString("DefaultConnection")
    );

    Console.WriteLine("=========== PARAMETROS ===========");
    Console.WriteLine($"Jefe: {vCodJefeNave}");
    Console.WriteLine($"Inicio: {vHoraInicioActividad}");
    Console.WriteLine($"Fin: {vHoraFinalActividad}");
    Console.WriteLine($"Lote: {cCodLote}");
    Console.WriteLine($"Page: {page}");
    Console.WriteLine($"PageSize: {pageSize}");

    var result = await connection.QueryMultipleAsync(
        "SPC05_ListaActividadesTemporada",
        new
        {
            vCodJefeNave,
            cCodLote,
            vHoraInicioActividad,
            vHoraFinalActividad,
            Page = page,
            PageSize = pageSize
        },
        commandType: CommandType.StoredProcedure,
        commandTimeout: 600
    );

    //---------------------------------------
    // RESULTSET 1
    //---------------------------------------
    var total = await result.ReadFirstAsync<int>();
    Console.WriteLine("TOTAL FILTRADO:");
    Console.WriteLine(total);

    //---------------------------------------
    // RESULTSET 2
    //---------------------------------------
    dynamic resumen = await result.ReadFirstAsync();

    Console.WriteLine("RESUMEN GLOBAL:");
    Console.WriteLine($"Total: {resumen.TotalActividades}");
    Console.WriteLine($"ConPermiso: {resumen.ConPermiso}");
    Console.WriteLine($"Solicitaron: {resumen.SolicitaronPermiso}");

    //---------------------------------------
    // RESULTSET 3
    //---------------------------------------
    dynamic totalSurcosRow = await result.ReadFirstAsync();

    int totalSurcos = Convert.ToInt32(
        totalSurcosRow.TotalSurcos ?? 0
    );

    Console.WriteLine("TOTAL SURCOS:");
    Console.WriteLine(totalSurcos);

    //---------------------------------------
    // RESULTSET 4
    //---------------------------------------
    var actividades = (
        await result.ReadAsync<ActividadTemporadaModel>()
    ).ToList();

    Console.WriteLine("ACTIVIDADES:");
    Console.WriteLine($"Cantidad: {actividades.Count}");

    foreach (var item in actividades.Take(5))
    {
        Console.WriteLine(
            $"{item.Cod_empleado} | " +
            $"{item.Cod_actividad} | " +
            $"{item.Cod_avance} | " +
            $"{item.Cod_nave} | " +
            $"{item.Cod_tabla} | " +
            $"{item.Fecha_proceso}"
        );
    }

    //---------------------------------------
    // RESULTSET 5
    //---------------------------------------
    var surcos = (
        await result.ReadAsync<SurcoModel>()
    ).ToList();

    Console.WriteLine("SURCOS:");
    Console.WriteLine($"Cantidad: {surcos.Count}");

    foreach (var item in surcos.Take(10))
    {
        Console.WriteLine(
            $"{item.Cod_empleado} | " +
            $"{item.Cod_actividad} | " +
            $"{item.Cod_avance} | " +
            $"{item.Cod_nave} | " +
            $"{item.Cod_tabla} | " +
            $"{item.No_surco} | " +
            $"{item.Fecha_proceso}"
        );
    }

    //---------------------------------------
    // RESULTSET 6
    //---------------------------------------
    var lotes = (
        await result.ReadAsync<LoteModel>()
    ).ToList();

    Console.WriteLine("LOTES:");
    Console.WriteLine($"Cantidad: {lotes.Count}");

    foreach (var item in lotes)
    {
        Console.WriteLine(
            $"{item.Cod_lote} | {item.Nom_lote}"
        );
    }

    Console.WriteLine("=========== FIN RESPONSE ===========");

    return Ok(new
    {
        total = Convert.ToInt32(
            resumen.TotalActividades ?? 0
        ),
        totalFiltrado = total,
        conPermiso = Convert.ToInt32(
            resumen.ConPermiso ?? 0
        ),
        solicitaronPermiso = Convert.ToInt32(
            resumen.SolicitaronPermiso ?? 0
        ),
        totalSurcos,
        page,
        pageSize,
        actividades,
        surcos,
        lotes
    });
}
    }
}