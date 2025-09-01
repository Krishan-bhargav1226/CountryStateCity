using CountryStateCity.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CountryStateCity.Data.States
{
    public interface IStateRepository
    {
        Task<State> CreateState(State state);
        Task<List<State>> GetAllStates();
        Task<State> GetState(int id);
        Task<State> UpdateState(int id, State state);
        Task DeleteState(int id);
    }
}
