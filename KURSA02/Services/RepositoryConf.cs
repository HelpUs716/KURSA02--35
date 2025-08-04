using KURSA02.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KURSA02.Services
{
    public class RepositoryConf
    {
        public async Task<List<ConferenceParticipation>> GetAllConfAsync()
        {
            using var db = new DatabaseContext();
            await db.Database.ExecuteSqlRawAsync("PRAGMA foreign_keys = ON;");
            return await db.ConferenceParticipations.Include(cp => cp.Person).ToListAsync();
        }

        public async Task AddConfCommandAsync(ConferenceParticipation conf)
        {
            using var db = new DatabaseContext();
            await db.Database.ExecuteSqlRawAsync("PRAGMA foreign_keys = ON;");

            bool personExists = await db.People.AnyAsync(p => p.Id == conf.PersonId);
            if (!personExists)
                throw new InvalidOperationException($"Person с Id={conf.PersonId} не найден.");

            await db.ConferenceParticipations.AddAsync(conf);
            await db.SaveChangesAsync();
        }

        public async Task EditConfCommandAsync(ConferenceParticipation conf)
        {
            using var db = new DatabaseContext();
            await db.Database.ExecuteSqlRawAsync("PRAGMA foreign_keys = ON;");

            var entry = await db.ConferenceParticipations.FindAsync(conf.Id);
            if (entry != null)
            {
                entry.Type = conf.Type;
                entry.DataPay = conf.DataPay;
                entry.Hotel = conf.Hotel;
                entry.NeedsAccommodation = conf.NeedsAccommodation;
                await db.SaveChangesAsync();
            }
        }

        public async Task DeleteConfCommandAsync(ConferenceParticipation conf)
        {
            using var db = new DatabaseContext();
            await db.Database.ExecuteSqlRawAsync("PRAGMA foreign_keys = ON;");
            db.ConferenceParticipations.Remove(conf);
            await db.SaveChangesAsync();
        }
    }
}