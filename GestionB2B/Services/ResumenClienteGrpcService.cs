using GestionB2B.Grpc;
using Grpc.Core;
using System.Globalization;

namespace GestionB2B.Services
{
    public class ResumenClienteGrpcService
        : ResumenClienteGrpc.ResumenClienteGrpcBase
    {
        private readonly IGestionB2BService _service;

        public ResumenClienteGrpcService(
            IGestionB2BService service)
        {
            _service = service;
        }

        public override async Task<ResumenRespuesta> ConsultarResumen(
            ResumenSolicitud request,
            ServerCallContext context)
        {
            string ruc = request.Ruc.Trim();

            if (!System.Text.RegularExpressions.Regex.IsMatch(
                ruc, @"\A[0-9]{11}\z"))
            {
                throw new RpcException(new Status(
                    StatusCode.InvalidArgument,
                    "El RUC debe contener 11 dígitos."));
            }

            var resultado =
                await _service.EstadoCuentaPorRucAsync(ruc);

            var resumen = resultado.Resumen;

            if (resumen == null)
            {
                throw new RpcException(new Status(
                    StatusCode.NotFound,
                    "Cliente no encontrado."));
            }

            return new ResumenRespuesta
            {
                IdCliente = resumen.IdCliente,
                Ruc = resumen.RUC,
                RazonSocial = resumen.RazonSocial,
                TotalOperaciones = resumen.TotalOperaciones,
                CantidadDeudasPendientes =
                    resumen.CantidadDeudasPendientes,
                MontoTotalPendiente =
                    resumen.MontoTotalPendiente.ToString(
                        CultureInfo.InvariantCulture),
                MontoTotalPagado =
                    resumen.MontoTotalPagado.ToString(
                        CultureInfo.InvariantCulture)
            };
        }
    }
}
