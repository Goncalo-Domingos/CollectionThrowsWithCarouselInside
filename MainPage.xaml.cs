using CollectionThrowsWithCarouselInside.ViewModel;

namespace CollectionThrowsWithCarouselInside
{
    public partial class MainPage : ContentPage
    {

        public MainPage(MainPageViewModel mainPageViewModel)
        {
            InitializeComponent();
            BindingContext = mainPageViewModel;
        }

    }
}
