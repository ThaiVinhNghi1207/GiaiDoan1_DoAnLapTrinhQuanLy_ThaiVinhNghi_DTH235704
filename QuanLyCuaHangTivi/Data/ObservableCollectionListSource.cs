using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace QuanLyCuaHangTivi.Data
{
    public class ObservableCollectionListSource<T> : ObservableCollection<T>, IListSource where T : class
    {
        private IBindingList _bindingList;
        bool IListSource.ContainsListCollection { get { return false; } }
        System.Collections.IList IListSource.GetList()
        {
            return _bindingList ?? (_bindingList = this.ToBindingList());
        }
    }
}