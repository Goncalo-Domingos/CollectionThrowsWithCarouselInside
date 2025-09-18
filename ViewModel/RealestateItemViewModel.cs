namespace CollectionThrowsWithCarouselInside.ViewModel
{
    public class RealestateItemViewModel
    {
        public string Id { get; }
        public string Title { get; }
        public string Address { get; }
        public decimal Price { get; }
        public IReadOnlyList<string> ImageUrls { get; }
        public RealestateItemViewModel(Listing listing)
        {
            Id = listing.Id;
            Title = listing.Title;
            Address = listing.Address;
            Price = listing.Price;
            ImageUrls = listing.ImageUrls;
        }
    }
}