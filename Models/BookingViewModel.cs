namespace FYP__MehfilBook_.Models
{
    public class BookingViewModel
    {
        public Banquet Banquet { get; set; }
        public Quotations Quotation { get; set; }
        public List<Package> Vendors { get; set; }
        public Package SelectedPackage { get; set; }
    }
}
