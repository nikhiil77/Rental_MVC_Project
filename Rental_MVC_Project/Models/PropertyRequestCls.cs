using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Rental_MVC_Project.Models
{
    public class PropertyRequestCls
    {
        public int requestid { get; set; }
        public int propertyid { get; set; }
        public int renterid { get; set; }
        public DateTime? checkindate { get; set; }
        public DateTime? checkoutdate { get; set; }
        public string message { get; set; }
        public DateTime requestdate { get; set; }
        public string status { get; set; }
        public string ownerresponse { get; set; }
        public DateTime? visitdate { get; set; }
        public TimeSpan? visittime { get; set; }
        // to display in renter and owner dashboard to view the applied requests
        public string propertyname { get; set; }
        public string ownername { get; set; }
        public string rentername { get; set; }
        public string listingtype { get; set; }
    }
}