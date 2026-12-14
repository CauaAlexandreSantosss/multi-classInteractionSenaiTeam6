using API_CINESENAI.Services;
using CineSenai.API.Interfaces;
using CineSenai.API.Repositories;

namespace CineSenai.API.Services
{
    public class GetewaySimulado : IGetewayPagamento
    {
        public ResultadoGeteway Cobrar(decimal valor, string metodo)
        {
            return new ResultadoGeteway(true);
        }
       
    }
}


 // "Cobrador de mentira" para desenvolver e testar sem dinheiro real.
// Para trocar por um gateway real, crie outra classe que implemente IGatewayPagamento
// e troque UMA linha no Program.cs.