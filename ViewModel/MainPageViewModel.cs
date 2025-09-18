using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CollectionThrowsWithCarouselInside.ViewModel;

public partial class MainPageViewModel:ObservableObject
{
    public ObservableCollection<RealestateItemViewModel>? Items { get; }
    public MainPageViewModel(IRealestateRepository repo)
    {
        Items = new ObservableCollection<RealestateItemViewModel>(repo.Get().Select(listing => new RealestateItemViewModel(listing)));
    }
}

