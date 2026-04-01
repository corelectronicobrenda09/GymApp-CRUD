using GymApp.Models;
using GymApp.Repository;

namespace GymApp.Services;

class MiembroService
{
    private readonly MiembroRepository _repo;

    public MiembroService(MiembroRepository repo)
    {
        _repo = repo;
    }

    public List<MiembroModel> SelectAll()
    {
        return _repo.SelectAll();
    }

    public int Insert(string nombre, string cedula, string telefono)
    {
        return _repo.Insert(nombre, cedula, telefono);
    }

    public MiembroModel? GetByCedula(string cedula)
    {
        return _repo.GetByCedula(cedula);
    }

    public int UpdateTelefono(string telefono, string cedula)
    {
        return _repo.UpdateTelefono(telefono, cedula);
    }

    public int Delete(string cedula)
    {
        return _repo.Delete(cedula);
    }
}