using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace SSimulyasiya.Models.Base
{
    public class BaseEntity
    {

                public int Id { get; set; }
                public bool isDeletet { get; set; }
             public DateTime CreatedAt { get; set; }
    }
}

//namespace Smulasya2.Models.Base
//{
//    public class BaseEntitiy
//    {
//        public int Id { get; set; }
//        public bool isDeletet { get; set; }
//        public DateTime CreatedAt { get; set; }
//    }
//}