using Microsoft.EntityFrameworkCore;
using REST.Data;
using REST.Models.Domain;

namespace REST.Componentes
{
    public class UsuariosModel
    {
        private readonly ApiDbContext apiDbContext;

        public List<Usuario> Usuarios { get; set; }

        public UsuariosModel(ApiDbContext apiDbContext)
        {
            this.apiDbContext = apiDbContext;
        }

        public async Task OnGet()
        {
            Usuarios = await apiDbContext.Usuarios.ToListAsync();
        }
    }
}