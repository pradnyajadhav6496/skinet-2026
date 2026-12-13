using System;
using Core.Entities;
using Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class CartController(ICartService cartService) : BaseApiController
{
    [HttpGet]
    public async Task<ActionResult<ShoppingCart?>> GetCartById( string id)
    {
        var cart = await cartService.GetCartAsync(id);
        return Ok(cart ?? new ShoppingCart { Id = id });
    }

    [HttpPost]
    public async Task<ActionResult<ShoppingCart?>> SetCart(ShoppingCart cart)
    {
        var updatedCart = await cartService.SetCartAsync(cart);
        if (updatedCart == null)
        {
            return BadRequest("Could not update cart.");
        }
        return Ok(updatedCart);
    }

    [HttpDelete]
    public async Task<ActionResult<bool>> DeleteCart(string id)
    {
        var deleted = await cartService.DeleteCartAsync(id);
        if (!deleted)
        {
            return BadRequest("Could not delete cart.");
        }
        return Ok();
    }
}
