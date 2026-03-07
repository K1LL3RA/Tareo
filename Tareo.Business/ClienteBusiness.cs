using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Base;
using Tareo.Business.Entities;
using Tareo.Business.Entities.Cliente;
using Tareo.Business.Entities.UnidadCliente;
using Tareo.Business.Interfaces;
using Tareo.DataAccess.Entities;
using Tareo.DataAccess.Interfaces;
using Tareo.Infrastructure.Helper;

namespace Tareo.Business
{
    public class ClienteBusiness : BaseBusiness, IClienteBusiness
    {
        private readonly IClienteRepository clienteRepository;
        private readonly IUnidadClienteRepository unidadClienteRepository;
        public ClienteBusiness(IClienteRepository clienteRepository, IUnidadClienteRepository unidadClienteRepository)
        {
            this.clienteRepository = clienteRepository;
            this.unidadClienteRepository = unidadClienteRepository;
        }
        public ResponseDTO<int> Actualizar(ClienteRegistroDTO request)
        {
            var response = new ResponseDTO<int>();
            try
            {
                var transaccion = clienteRepository.BeginTransaction();
                response.Respuesta = clienteRepository.Actualizar(BusinessHelper.MapEntity<ClienteDTO, Cliente>(request));
                if (request.Unidades != null)
                {
                    unidadClienteRepository.BeginTransaction(transaccion);
                    request.Unidades.ToList().ForEach(unidad =>
                    {
                        unidad.CodCliente = request.CodCliente;
                        unidad.UsuarioModificacion = request.UsuarioModificacion;
                        if (unidad.CodUnidadCliente == 0)
                            unidadClienteRepository.Agregar(BusinessHelper.MapEntity<UnidadClienteDTO, UnidadCliente>(unidad));
                        else
                            unidadClienteRepository.Actualizar(BusinessHelper.MapEntity<UnidadClienteDTO, UnidadCliente>(unidad));
                    });
                }
                clienteRepository.Commit();
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                clienteRepository.Rollback();
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<int> Agregar(ClienteRegistroDTO request)
        {
            var response = new ResponseDTO<int>();
            try
            {
                var transaccion = clienteRepository.BeginTransaction();
                response.Respuesta = clienteRepository.Agregar(BusinessHelper.MapEntity<ClienteDTO, Cliente>(request));
                if (request.Unidades != null)
                {
                    unidadClienteRepository.BeginTransaction(transaccion);
                    request.Unidades.ToList().ForEach(unidad =>
                    {
                        unidad.CodCliente = response.Respuesta;
                        unidad.UsuarioCreacion = request.UsuarioCreacion;
                        unidadClienteRepository.Agregar(BusinessHelper.MapEntity<UnidadClienteDTO, UnidadCliente>(unidad));
                    });
                }
                clienteRepository.Commit();
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                clienteRepository.Rollback();
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<IEnumerable<ClienteDTO>> ListarPor(ClienteConsultaDTO request)
        {
            var response = new ResponseDTO<IEnumerable<ClienteDTO>>();
            try
            {
                response.Respuesta = clienteRepository.ListarPor(new Cliente { Razon_Social = request.RazonSocial, Ruc = request.Ruc, Usuario_Creacion = request.Usuario })
                    .Select(x => BusinessHelper.MapEntity<Cliente, ClienteDTO>(x));
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                response.Header = HeaderError(ex);
            }
            return response;
        }

        public ResponseDTO<ClienteDTO> ObtenerPorId(int id)
        {
            var response = new ResponseDTO<ClienteDTO>();
            try
            {
                response.Respuesta = BusinessHelper.MapEntity<Cliente, ClienteDTO>(clienteRepository.ObtenerPorId(id));
                response.Header = HeaderOk();
            }
            catch (Exception ex)
            {
                response.Header = HeaderError(ex);
            }
            return response;
        }
    }
}
