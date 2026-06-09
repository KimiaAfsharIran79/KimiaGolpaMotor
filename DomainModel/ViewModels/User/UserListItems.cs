using DomainModel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModel.ViewModels
{
    public class UserListItems
    {
        public string UserId { get; set; }
        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? Province { get; set; }

        public string? City { get; set; }
        public string EmailAddress { get; set; }

        public string PhoneNumber { get; set; }
        public DateTime RegisterDate { get; set; } 

        public int? TotalEarnedPoints { get; set; }

        public int? TotalSettledPoints { get; set; }

        public int? RemainedPoints { get; set; }

        public int? TotalRegisteredCards { get; set; }

    }
}
