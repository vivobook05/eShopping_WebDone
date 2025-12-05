using System;

namespace eShopping_Web.Models
{
    public class ThongKeThangVM
    {
        public string ThangLabel { get; set; }   // MM/yyyy
        public int OrderCount { get; set; }      // Số đơn
        public decimal Revenue { get; set; }     // Doanh thu
    }
}
