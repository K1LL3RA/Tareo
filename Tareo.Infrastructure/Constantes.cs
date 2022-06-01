using System;

namespace Tareo.Infrastructure
{
    public static class Constantes
    {
        public struct UrlServicios
        {
            public static readonly string API_TAREO = AppSettings.GetValue("Api:Tareo");
        }
        public struct RutaArchivos
        {
            public static readonly string COTIZACION = AppSettings.GetValue("RutaArchivo:Cotizacion");
            public static readonly string VALORIZACION = AppSettings.GetValue("RutaArchivo:Valorizacion");
            public static readonly string TEMPORAL = AppSettings.GetValue("RutaArchivo:Temporal");
        }
        public struct TipoRutaArchivo
        {
            public const int COTIZACION = 1;
            public const int VALORIZACION = 2;
        }
        public struct Mensajes
        {
            public const string EXISTEN_INCONSISTENCIAS = "Se encontraron inconsistencias.";
            public const string ACCION_OK = "La acción se ejecutó correctamente.";
        }
        public struct VariablesSesion
        {
            public const string USUARIO = "usuario";
            public const string USUARIO_LOGIN = "usuario_login";
            public const string MENU = "menu";
            public const string CLIENTE = "cliente";
            public const string CONTRATO_CLIENTE = "contrato_cliente";
            public const string RECURSO = "recurso";
            public const string CARGO_RECURSO = "cargo_recurso";
            public const string FRENTE_CLIENTE = "frente_cliente";
            public const string COTIZACION_CLIENTE = "cotizacion_cliente";
            public const string TAREO = "tareo";
            public const string VALORIZACION = "valorizacion";
            public const string CONCEPTO = "concepto";
        }
        public struct VariablesTempData
        {
            public const string MENSAJE = "mensaje";
        }
        public struct AccionDB
        {
            public const string INSERT = "I";
            public const string UPDATE = "U";
            public const string DELETE = "D";
        }
        public struct Moneda
        {
            public const string SOLES = "PEN";
            public const string DOLARES = "USD";
        }
        public struct TipoPrecio
        {
            public const int DIARIO = 1;
            public const int MENSUAL = 2;
            public const int UNITARIO = 3;
        }
        public struct TipoConcepto
        {
            public const string TAREO_AUTOMATICO = "T";
            public const string TAREO_MANUAL = "NTR";
            public const string VALORIZACION = "FI";
        }
    }
}
