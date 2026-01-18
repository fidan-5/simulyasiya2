//using SSimulyasiya.Models;

//namespace SSimulyasiya.Models
//{
//    public class Members: BaseEntity
//    {
//        public string Name { get; set; }
//        public string Job { get; set; }
//        public string Image { get; set; }
//    }
//}


using SSimulyasiya.Models.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace SSimulyasiya.Models
{
    public class Member : BaseEntitiy
    {
        public string FullName { get; set; }
        public string Position { get; set; }
        public string ImageUrl { get; set; }

    }
}
