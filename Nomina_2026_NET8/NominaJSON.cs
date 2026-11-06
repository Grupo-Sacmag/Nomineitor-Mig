using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nomina_2026_NET8
{
    /// Formato en archivo: { Data, Hmac, FechaGeneracion, TipoNomina, UsuarioModificacion, Quincena }
    public class EncryptedJsonPackage
    {
        public string Data { get; set; }
        public string Hmac { get; set; }
        public string FechaGeneracion { get; set; }
        public string TipoNomina { get; set; }
        public string UsuarioModificacion { get; set; }
        public string Quincena { get; set; }
    }

    /// Registro individual de nómina dentro del payload descifrado.
    public class NominaJSON
    {
        public string idNomina { get; set; }
        public string Nombre { get; set; }
        public decimal DiasT { get; set; }
        public decimal Aguinaldo { get; set; }
        public decimal PTU { get; set; }
        public decimal Bono { get; set; }
        public decimal Compensaciones { get; set; }
        public decimal PrimaAntiguedad { get; set; }
        public decimal Indemnizacion { get; set; }
        public decimal SueldoVacaciones { get; set; }
        public decimal AguinaldoFiniquito { get; set; }
        public decimal PrimaVacacionalFiniquito { get; set; }
        public decimal ISRCalculado { get; set; }     // ImpTot
        public decimal SubsidioAplicado { get; set; } // subapl
        public decimal SubsidioNoAplicado { get; set; } // subNap
        public decimal CreditoAplicado { get; set; } // CreTot
        public decimal CreditoPagado { get; set; } // CredNe
        public decimal Sueldo { get; set; }
        public decimal hsNorm { get; set; }
        public decimal hsDobles { get; set; }
        public decimal hsTriples { get; set; }
        public decimal OF { get; set; }
        public decimal Pvacacional { get; set; }
        public decimal Otras { get; set; }
        public decimal PercExenta { get; set; }
        public decimal TotalIngr { get; set; }
        public decimal ISTP { get; set; }
        public decimal SubPEmpl { get; set; }
        public decimal IMSS { get; set; }
        public decimal Prestamos { get; set; }
        public decimal Fonacot { get; set; }
        public decimal PensionAlimenticia { get; set; }
        public decimal Infonavit { get; set; }
        public decimal TotalDeduc { get; set; }
        public decimal Neto { get; set; }
        public string Banamex { get; set; }
    }

    public sealed class NominaDocumentoV3
    {
        public int Version { get; set; } = 3;

        public Guid IdArchivo { get; set; } = Guid.NewGuid();

        // Nombre original, incluida la extensión. Se conserva aunque posteriormente se copie o cambie el nombre físico del archivo.
        public string NombreArchivo { get; set; } = "";

        public DateTimeOffset FechaCreacionUtc { get; set; } = DateTimeOffset.UtcNow;

        // Metadatos internos, protegidos por el cifrado.
        public string EquipoOrigen { get; set; } = Environment.MachineName;

        public string UsuarioOrigen { get; set; } = Environment.UserName;

        public string TipoNomina { get; set; } = "";
        public string TipoEspecial { get; set; } = "";
        public string Motivo { get; set; } = "";

        public int Anio { get; set; }
        public int Mes { get; set; }
        public string Quincena { get; set; } = "";

        public List<NominaEmpleadoV3> Empleados { get; set; } = new();
    }

    public sealed class NominaEmpleadoV3
    {
        public int IdEmpleado { get; set; }
        public string Nombre { get; set; } = "";

        public decimal DiasTrabajados { get; set; }

        // Cada percepción económica aparece una sola vez.
        public Dictionary<string, decimal> Conceptos { get; set; } = new(StringComparer.OrdinalIgnoreCase);

        // Exención asociada al concepto al que pertenece.
        public Dictionary<string, decimal> Exenciones { get; set; } = new(StringComparer.OrdinalIgnoreCase);

        // Retenciones y deducciones.
        // Los subsidios conservarán su signo contable.
        public Dictionary<string, decimal> Deducciones { get; set; } = new(StringComparer.OrdinalIgnoreCase);

        // Información fiscal complementaria que no debe
        // sumarse directamente a ingresos ni deducciones.
        public Dictionary<string, decimal> DatosFiscales { get; set; } = new(StringComparer.OrdinalIgnoreCase);

        // Cantidades físicas, como horas trabajadas.
        // No confundirlas con importes monetarios.
        public Dictionary<string, decimal> Cantidades { get; set; } = new(StringComparer.OrdinalIgnoreCase);

        // Newtonsoft.Json omitirá estas colecciones cuando no contengan información.
        public bool ShouldSerializeDatosFiscales()
        {
            return DatosFiscales != null && DatosFiscales.Count > 0;
        }

        public bool ShouldSerializeCantidades()
        {
            return Cantidades != null && Cantidades.Count > 0;
        }

        public decimal TotalIngresos { get; set; }
        public decimal TotalExento { get; set; }
        public decimal IngresoGravableInicial { get; set; }
        public decimal TotalDeducciones { get; set; }
        public decimal Neto { get; set; }

        public string Banamex { get; set; } = "";
    }

    public sealed class PaqueteNominaV3
    {
        public int Version { get; set; } = 3;
        public string Algoritmo { get; set; } = "AES-256-GCM";

        public string Nonce { get; set; } = "";
        public string Data { get; set; } = "";
        public string Tag { get; set; } = "";
    }
}
