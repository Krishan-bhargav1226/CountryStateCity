using CountryStateCity.Data.Data;
using CountryStateCity.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryStateCity.Data.States
{
    public class StateRepository:IStateRepository
    {
        private readonly ProjectContext _context;
        public StateRepository(ProjectContext context)
        {
            _context = context;

        }
        public async Task<State> CreateState(State state)
        {
            _context.Add(state);
            await _context.SaveChangesAsync();

            return state;
        }


        public async Task<List<State>> GetAllStates()
        {
            return await _context.States.ToListAsync();
        }

        public async Task<State> GetState(int id)
        {
            return await _context.States.FindAsync(id);
        }

        public async Task<State> UpdateState(int id, State input)
        {
            State state = await _context.States.FindAsync(id);
            if (state != null)
            {
                state.StateName = input.StateName;
                state.UpdatedDate = DateTime.Now;
                _context.Update(state);
                await _context.SaveChangesAsync();
            }
            return state;
        }

        public async Task DeleteState(int id)
        {
            State state = _context.States.Find(id);
            if (state != null)
            {
                _context.Remove(state);
                await _context.SaveChangesAsync();
            }
        }

    }
}
