using CountryStateCity.Application.DTO;
using CountryStateCity.Data.States;
using CountryStateCity.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CountryStateCity.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StateController : ControllerBase
    {
        private readonly IStateRepository _state;
        public StateController(IStateRepository state) 
        {
            _state = state;
        }
        [HttpPost]
        public async Task<int> Post(CreateUpdateStateDTO input)
        {
            var state = new State();

            state.StateName = input.StateName;
           

            await _state.CreateState(state);
            //database projectcontext 

            return state.Id;
        }
        [HttpGet]
        public async Task<List<State>> GetAll()
        {
            return await _state.GetAllStates();
        }

        [HttpGet("{id}")]
        public async Task<State> Get(int id)
        {
            return await _state.GetState(id);
        }
        [HttpPut("{id}")]
        public async Task Put(int id, CreateUpdateStateDTO input)
        {
            var state = await _state.GetState(id);
            if (state != null)
            {
                state.StateName = input.StateName;
                state.UpdatedDate = DateTime.Now;
                await _state.UpdateState(id, state);
            }
        }

        [HttpDelete("{id}")]
        public async Task Delete(int id)
        {
            await _state.DeleteState(id);
        }

    }
}
