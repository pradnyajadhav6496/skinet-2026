using System;
using Core.Entities;

namespace Core.Interfaces;

public interface ICartService
{
    public Task<ShoppingCart?> GetCartAsync(string key);
    public Task<ShoppingCart?> SetCartAsync(ShoppingCart cart);
    public Task<bool> DeleteCartAsync(string key);    
}
