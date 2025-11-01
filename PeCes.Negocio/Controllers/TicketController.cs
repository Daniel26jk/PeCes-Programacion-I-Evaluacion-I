using System;
using System.Collections.Generic;
using System.Linq;
using PeCes.Data.Entities;
using PeCes.Negocio.Models;

namespace PeCes.Negocio.Controllers
{
    public static class TicketController
    {
        public static string Create(Ticket t)
        {
            //  Mapear Cliente modelo → ClienteEntity
            ClienteEntity clienteE;
            if (t.Cliente is Empresa e)
            {
                clienteE = new EmpresaEntity
                {
                    Id = e.Id,
                    Nombre = e.Nombre,
                    Rut = e.Rut,
                    Telefono = e.Telefono,
                    Email = e.Email,
                    RazonSocial = e.RazonSocial
                };
            }
            else if (t.Cliente is PersonaNatural p)
            {
                clienteE = new PersonaNaturalEntity
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    Rut = p.Rut,
                    Telefono = p.Telefono,
                    Email = p.Email
                };
            }
            else
            {
                throw new ArgumentException("Tipo de cliente no soportado");
            }

            //  Crear la entidad TicketEntity
            var ticketE = new TicketEntity
            {
                Cliente = clienteE,
                Producto = t.Producto,
                Descripción = t.Descripcion,
                Estado = t.Estado
            };

            //  Agregar a la colección en memoria
            TicketEntityCollection.ListadoTickets.Add(ticketE);
            return "Ticket creado con éxito";
        }

        public static Ticket Read(string id)
        {
            var te = TicketEntityCollection.ListadoTickets
                     .Find(x => x.Id == id);
            if (te == null)
                return null;

            // Mapear entidad → modelo
            Cliente cliente;
            if (te.Cliente is EmpresaEntity ee)
            {
                cliente = new Empresa
                {
                    Id = ee.Id,
                    Nombre = ee.Nombre,
                    Rut = ee.Rut,
                    Telefono = ee.Telefono,
                    Email = ee.Email,
                    RazonSocial = ee.RazonSocial
                };
            }
            else // PersonaNaturalEntity
            {
                var pe = (PersonaNaturalEntity)te.Cliente;
                cliente = new PersonaNatural
                {
                    Id = pe.Id,
                    Nombre = pe.Nombre,
                    Rut = pe.Rut,
                    Telefono = pe.Telefono,
                    Email = pe.Email
                };
            }

            return new Ticket
            {
                Id = te.Id,
                Cliente = cliente,
                Producto = te.Producto,
                Descripcion = te.Descripción,
                Estado = te.Estado
            };
        }

        public static string Update(
            string id,
            string producto,
            string descripcion,
            string estado,
            string email,
            string telefono)
        {
            var te = TicketEntityCollection.ListadoTickets
                     .Find(x => x.Id == id);
            if (te == null)
                return "Error: ticket no encontrado";

            //  Actualizar campos del ticket
            te.Producto = producto;
            te.Descripción = descripcion;
            te.Estado = estado;

            //  Actualizar datos del cliente
            te.Cliente.Email = email;
            te.Cliente.Telefono = telefono;

            return "Ticket actualizado con éxito";
        }

        public static string Delete(string id)
        {
            var te = TicketEntityCollection.ListadoTickets
                     .Find(x => x.Id == id);
            if (te == null)
                return "Error: ticket no encontrado";

            TicketEntityCollection.ListadoTickets.Remove(te);
            return "Ticket eliminado con éxito";
        }

        public static List<Ticket> ReadAll()
        {
            var resultado = new List<Ticket>();
            foreach (var te in TicketEntityCollection.ListadoTickets)
            {
                // Mapear entidad → modelo
                Cliente cliente;
                if (te.Cliente is EmpresaEntity ee)
                {
                    cliente = new Empresa
                    {
                        Id = ee.Id,
                        Nombre = ee.Nombre,
                        Rut = ee.Rut,
                        Telefono = ee.Telefono,
                        Email = ee.Email,
                        RazonSocial = ee.RazonSocial
                    };
                }
                else
                {
                    var pe = (PersonaNaturalEntity)te.Cliente;
                    cliente = new PersonaNatural
                    {
                        Id = pe.Id,
                        Nombre = pe.Nombre,
                        Rut = pe.Rut,
                        Telefono = pe.Telefono,
                        Email = pe.Email
                    };
                }

                resultado.Add(new Ticket
                {
                    Id = te.Id,
                    Cliente = cliente,
                    Producto = te.Producto,
                    Descripcion = te.Descripción,
                    Estado = te.Estado
                });
            }
            return resultado;
        }

        public static List<Ticket> Search(string filtro)
        {
            filtro = filtro?.ToLower() ?? "";
            return ReadAll()
                .Where(t =>
                   t.Cliente.Nombre.ToLower().Contains(filtro) ||
                   t.Cliente.Rut.ToLower().Contains(filtro) ||
                   t.Estado.ToLower().Contains(filtro))
                .ToList();
        }
    }
}

