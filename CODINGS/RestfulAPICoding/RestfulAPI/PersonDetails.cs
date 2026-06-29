using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestfulAPI
{
    class PersonDetails
    {
        public string? Name { get; set; }
        public int Age { get; set; }

        public Gender Gender { get; set; }
    }

    public record PersonDetails1
    {
        public string? Name { get; set; }
        public int Age { get; set; }

        public Gender Gender { get; set; }
    }

    public enum Gender
    {
        Male,Female,Trans
    }
}
