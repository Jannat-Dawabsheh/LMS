using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.Models
{
    internal class Member:AbstractPerson
    {
        public Member(int Id,string Name) {
            this.Id = Id;
            this.Name = Name;
          
        }


        public override void DisplayInfo()
        {
            Console.WriteLine($"Member Id: {Id}  , Name: {Name}  ");

        }
    }
}
