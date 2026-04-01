using System.Collections.Generic;
using System.Linq;
using GymApp.Database;
using GymApp.Models;

namespace GymApp.Repository
{
    public class MiembroRepository
    {
        private readonly AppDbContext _context;

        public MiembroRepository(AppDbContext context)
        {
            _context = context;
        }

        
        public List<MiembroModel> SelectAll()
        {
            return _context.Miembros.ToList();
        }

        
        public int Insert(string nombre, string cedula, string telefono)
        {
            var miembro = new MiembroModel
            {
                NombreCompleto = nombre,
                Cedula = cedula,
                Telefono = telefono
            };

            _context.Miembros.Add(miembro);
            return _context.SaveChanges();
        }

        
        public MiembroModel? GetByCedula(string cedula)
        {
            return _context.Miembros
                .FirstOrDefault(m => m.Cedula == cedula);
        }

       
        public int UpdateTelefono(string telefono, string cedula)
        {
            var miembro = _context.Miembros
                .FirstOrDefault(m => m.Cedula == cedula);

            if (miembro != null)
            {
                miembro.Telefono = telefono;
                return _context.SaveChanges();
            }

            return 0;
        }

        
        public int Delete(string cedula)
        {
            var miembro = _context.Miembros
                .FirstOrDefault(m => m.Cedula == cedula);

            if (miembro != null)
            {
                _context.Miembros.Remove(miembro);
                return _context.SaveChanges();
            }

            return 0;
        }
    }
}