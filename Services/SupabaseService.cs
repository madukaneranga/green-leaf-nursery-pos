using Microsoft.Extensions.Configuration;
using NurseryPOS.Models;
using Client = Supabase.Client;

namespace NurseryPOS.Services;

public class SupabaseService
{
    private readonly Client _client;
    private readonly SessionService _session;

    public SupabaseService(IConfiguration configuration, SessionService session)
    {
        var url = configuration["Supabase:Url"] ?? throw new InvalidOperationException("Supabase:Url is missing in appsettings.json");
        var key = configuration["Supabase:AnonKey"] ?? throw new InvalidOperationException("Supabase:AnonKey is missing in appsettings.json");

        _client = new Client(url, key);
        _session = session;
    }

    public Client Client => _client;

    public async Task InitializeAsync()
    {
        await _client.InitializeAsync();
    }

    public async Task<Profile> SignInAsync(string email, string password)
    {
        var session = await _client.Auth.SignIn(email, password);
        if (session?.User == null)
            throw new InvalidOperationException("Sign in failed.");

        var profile = await GetProfileAsync(Guid.Parse(session.User.Id!));
        if (profile == null)
            throw new InvalidOperationException("No profile found for this user. Add a row in the profiles table.");

        _session.SetUser(profile);
        return profile;
    }

    public async Task SignOutAsync()
    {
        await _client.Auth.SignOut();
        _session.Clear();
    }

    public async Task<Profile?> GetProfileAsync(Guid userId)
    {
        var response = await _client.From<Profile>().Where(p => p.Id == userId).Get();
        return response.Models.FirstOrDefault();
    }

    public async Task<List<Product>> GetProductsAsync(bool activeOnly = true)
    {
        if (activeOnly)
        {
            var response = await _client.From<Product>()
                .Where(p => p.IsActive == true)
                .Order("name", Supabase.Postgrest.Constants.Ordering.Ascending)
                .Get();
            return response.Models;
        }

        var all = await _client.From<Product>()
            .Order("name", Supabase.Postgrest.Constants.Ordering.Ascending)
            .Get();
        return all.Models;
    }

    public async Task<Product> SaveProductAsync(Product product)
    {
        if (product.Id == Guid.Empty)
        {
            product.Id = Guid.NewGuid();
            var inserted = await _client.From<Product>().Insert(product);
            return inserted.Model ?? product;
        }

        await _client.From<Product>()
            .Where(p => p.Id == product.Id)
            .Update(product);
        return product;
    }

    public async Task DeleteProductAsync(Guid id)
    {
        await _client.From<Product>().Where(p => p.Id == id).Delete();
    }

    public async Task<List<Customer>> GetCustomersAsync()
    {
        var response = await _client.From<Customer>()
            .Order("name", Supabase.Postgrest.Constants.Ordering.Ascending)
            .Get();
        return response.Models;
    }

    public async Task<Customer> SaveCustomerAsync(Customer customer)
    {
        if (customer.Id == Guid.Empty)
        {
            customer.Id = Guid.NewGuid();
            var inserted = await _client.From<Customer>().Insert(customer);
            return inserted.Model ?? customer;
        }

        await _client.From<Customer>()
            .Where(c => c.Id == customer.Id)
            .Update(customer);
        return customer;
    }

    public async Task DeleteCustomerAsync(Guid id)
    {
        await _client.From<Customer>().Where(c => c.Id == id).Delete();
    }

    public async Task<Sale> CompleteSaleAsync(
        IReadOnlyList<CartLine> cart,
        Customer? customer,
        string paymentMethod,
        decimal? amountTendered,
        decimal? changeGiven)
    {
        if (cart.Count == 0)
            throw new InvalidOperationException("Cart is empty.");

        foreach (var line in cart)
        {
            if (line.Quantity > line.Product.StockQuantity)
                throw new InvalidOperationException($"Not enough stock for {line.Product.Name}. Available: {line.Product.StockQuantity}");
        }

        var subtotal = cart.Sum(l => l.LineTotal);
        const decimal taxRate = 0m;
        var tax = Math.Round(subtotal * taxRate, 2);
        var total = subtotal + tax;

        var sale = new Sale
        {
            Id = Guid.NewGuid(),
            CustomerId = customer?.Id,
            StaffId = _session.CurrentUser?.Id,
            Subtotal = subtotal,
            Tax = tax,
            Total = total,
            PaymentMethod = paymentMethod,
            AmountTendered = amountTendered,
            ChangeGiven = changeGiven
        };

        await _client.From<Sale>().Insert(sale);

        var items = cart.Select(line => new SaleItem
        {
            Id = Guid.NewGuid(),
            SaleId = sale.Id,
            ProductId = line.Product.Id,
            ProductName = line.Product.Name,
            UnitPrice = line.Product.Price,
            Quantity = line.Quantity,
            LineTotal = line.LineTotal
        }).ToList();

        await _client.From<SaleItem>().Insert(items);

        foreach (var line in cart)
        {
            line.Product.StockQuantity -= line.Quantity;
            await _client.From<Product>()
                .Where(p => p.Id == line.Product.Id)
                .Update(line.Product);
        }

        sale.CreatedAt = DateTimeOffset.UtcNow;
        return sale;
    }

    public async Task<List<Sale>> GetSalesForDateAsync(DateTime date)
    {
        var start = new DateTimeOffset(date.Date, TimeSpan.Zero);
        var end = start.AddDays(1);

        var response = await _client.From<Sale>()
            .Where(s => s.CreatedAt >= start && s.CreatedAt < end)
            .Order("created_at", Supabase.Postgrest.Constants.Ordering.Descending)
            .Get();

        return response.Models;
    }

    public async Task<List<SaleItem>> GetSaleItemsAsync(IEnumerable<Guid> saleIds)
    {
        var ids = saleIds.ToHashSet();
        if (ids.Count == 0)
            return [];

        var response = await _client.From<SaleItem>().Get();
        return response.Models.Where(i => ids.Contains(i.SaleId)).ToList();
    }

    public async Task<List<Profile>> GetProfilesAsync()
    {
        var response = await _client.From<Profile>().Get();
        return response.Models;
    }
}
