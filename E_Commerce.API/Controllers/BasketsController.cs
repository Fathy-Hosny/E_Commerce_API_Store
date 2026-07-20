using E_Commerce.Application.DTOs.Baskets;
using E_Commerce.Application.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    public class BasketsController(IBesketService besketService) : ApiBaseController
    {
        //Get        /api/BasketId?{Id} #Get Basket By Id
        [HttpGet("{Id}")]
        public async Task<ActionResult<BasketDto>> GetBasketById(string Id, CancellationToken ct= default)
        {
            var result =await besketService.GetBasketByIdAsync(Id, ct);
            return ToActionResult(result);
        }
        //Post      /api/Baskets        #Create or Update Basket
        [HttpPost]
        public async Task<ActionResult<BasketDto>> CreateOrUpdateBasket([FromBody] BasketDto basketDto, CancellationToken ct= default)
        {
            var result =await besketService.CreateOrUpdateBasketAsync(basketDto, null, ct);
            return ToActionResult(result);
        }
        //Delete   /api/Baskets/{Id}    #Delete Basket
        [HttpDelete("{Id}")]
        public async Task<ActionResult<bool>> DeleteBasket(string Id, CancellationToken ct= default)
        {
            var result =await besketService.DeleteBasketAsync(Id, ct);
            return ToActionResult(result);
        }

    }
}
