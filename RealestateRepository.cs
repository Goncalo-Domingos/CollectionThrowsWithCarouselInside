using CollectionThrowsWithCarouselInside.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionThrowsWithCarouselInside;

public class RealestateRepository : IRealestateRepository
{
    public RealestateRepository()
    {
        var random = Random.Shared;
        for (int i = 0; i < 25; i++)
        {
            _listings.Add(new()
            {
                Id = random.NextInt64().ToString(),
                Title = _typesOfHouses[random.Next(_typesOfHouses.Count)],
                Address = _typesOfAddresses[random.Next(_typesOfAddresses.Count)],
                Price = random.Next(100000, 1000000),
                ImageUrls = new List<string>
            {
                $"https://picsum.photos/id/{random.Next(1,1084)}/200/300",
                $"https://picsum.photos/id/{random.Next(1,1084)}/200/300",
                $"https://picsum.photos/id/{random.Next(1,1084)}/200/300",
            }

            });
        }
    }
    List<string> _typesOfHouses = new()
{
    "Apartment",
    "House",
    "Villa",
    "Cottage",
    "Bungalow",
    "Duplex",
    "Penthouse",
    "Studio",
    "Loft",
    "Farmhouse"
};
    public List<string> _typesOfAddresses = new()
{
    "123 Main St, Lisbon",
    "456 Ocean Ave, Porto",
    "789 Hill Rd, Faro",
    "101 River St, Coimbra",
    "202 Mountain Dr, Braga",
    "303 Lakeview Blvd, Aveiro",
    "404 Garden Ln, Evora",
    "505 Sunset Blvd, Setubal",
    "606 Forest Rd, Viseu",
    "707 Beachside Ave, Cascais"
};
    private readonly List<Listing> _listings = new();

    public IEnumerable<Listing> Get()
    {
        // Imagine this comes from an API with sorting
        return _listings;
    }

}
