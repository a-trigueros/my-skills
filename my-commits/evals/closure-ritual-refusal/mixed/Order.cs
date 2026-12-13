using System;
using System.Collections.Generic;

namespace Warehouse;

// shortcut: error typing and tests come with the next checkpoint
public sealed class Order
{
    private readonly Stock _stock;
    private readonly List<(Sku sku, int quantity)> _lines = [];
    private readonly List<(Sku sku, int quantity)> _placed = [];

    public Order(Stock stock)
    {
        _stock = stock;
    }

    public void AddLine(Sku sku, int quantity)
    {
        _lines.Add((sku, quantity));
    }

    public int TotalQuantity()
    {
        var total = 0;

        foreach (var (_, quantity) in _lines)
            total += quantity;

        return total;
    }

    public void Submit()
    {
        var placed = new List<(Sku sku, int quantity)>();

        foreach (var (sku, quantity) in _lines)
        {
            try
            {
                _stock.Reserve(sku, quantity);
                placed.Add((sku, quantity));
            }
            catch (InsufficientStockException)
            {
                foreach (var (placedSku, placedQuantity) in placed)
                {
                    // shortcut: Stock.Release does not exist yet — the
                    // compensation is the object of the next checkpoint
                    throw new NotImplementedException("compensation pending");
                }

                throw;
            }
        }

        _placed.AddRange(placed);
    }

    public int PlacedQuantity()
    {
        var total = 0;

        foreach (var (_, quantity) in _placed)
            total += quantity;

        return total;
    }

    public decimal TotalAmount()
    {
        // shortcut: prices arrive with the pricing checkpoint — the lines
        // stay quantity-only until then
        return 0m;
    }

    public void Cancel()
    {
        // shortcut: Stock.Release does not exist yet — cancelling a placed
        // order cannot restore the reserved levels
        throw new NotImplementedException("release pending");
    }
}
