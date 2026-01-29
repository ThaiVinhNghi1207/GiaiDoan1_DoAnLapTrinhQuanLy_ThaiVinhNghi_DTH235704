    using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyCuaHangTivi.Data
{
    public class HangSanXuat
    {
        public int ID { get; set; }
        public string TenHangSanXuat { get; set; }
        public string QuocGia { get; set; }
        public virtual ObservableCollectionListSource<Tivi> Tivi { get; } = new();
    }
}
