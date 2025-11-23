using CRUD_gigx.Models;

namespace CRUD_gigx.Services
{
    public interface IPersonaService
    {
        List<Persona> GetAll();
        Persona GetById(int id);
        Persona Create(Persona persona);
        Persona Update(int id, Persona persona);
        bool Delete(int id);
    }
    public class PersonaService : IPersonaService
    {
        private static List<Persona> personas = new()
        {
            new Persona {Id = 1, Nombre="Tomas", Edad=21, Cedula="1755430798"},
            new Persona {Id = 2, Nombre="Perejil", Edad=21, Cedula="1755430799"}
        };

        private static int nextId = 3;

        public List<Persona> GetAll() => personas;

        public Persona GetById(int id) => personas.FirstOrDefault(p => p.Id == id);

        public Persona Create(Persona persona)
        {
            persona.Id = nextId++;
            personas.Add(persona);
            return persona;
        }

        public Persona Update(int id, Persona persona)
        {
            Persona existente = personas.FirstOrDefault(p => p.Id==id);
            if (existente == null) return null;

            existente.Nombre = persona.Nombre;
            existente.Edad = persona.Edad;
            existente.Cedula = persona.Cedula;

            return existente;
        }
        public bool Delete(int id)
        {
            Persona persona  = personas.FirstOrDefault(p => p.Id == id);
            if (persona == null) return false;

            personas.Remove(persona);
            return true;
        }
    }
}
