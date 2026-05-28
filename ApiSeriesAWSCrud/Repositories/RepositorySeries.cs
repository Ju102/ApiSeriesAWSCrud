using ApiSeriesAWSCrud.Data;
using ApiSeriesAWSCrud.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiSeriesAWSCrud.Repositories
{
    public class RepositorySeries
    {
        private readonly SeriesDbContext context;

        public RepositorySeries(SeriesDbContext context)
        {
            this.context = context;
        }

        public async Task<List<Serie>> GetSeriesAsync()
        {
            return await this.context.Series.ToListAsync();
        }

        public async Task<Serie> FindSerieAsync(int id)
        {
            return await this.context.Series.FirstOrDefaultAsync(x => x.IdSerie == id);
        }

        public async Task CreateSerieAsync(Serie serie)
        {
            await this.context.Series.AddAsync(serie);
            await this.context.SaveChangesAsync();
        }

        public async Task<Serie> UpdateSerieAsync(Serie serie)
        {
            Serie search = await this.context.Series.FirstOrDefaultAsync(s => s.IdSerie == serie.IdSerie);
            if (search == null)
            {
                return null;
            }

            search.Nombre = serie.Nombre;
            search.Imagen = serie.Imagen;
            search.Anyo = serie.Anyo;

            await this.context.SaveChangesAsync();
            return search;
        }

        public async Task<int> DeleteSerieAsync(int id)
        {
            Serie search = await this.context.Series.FirstOrDefaultAsync(x => x.IdSerie == id);
            if (search == null)
            {
                return 0;
            }

            this.context.Series.Remove(search);
            return await this.context.SaveChangesAsync();
        }
    }
}
