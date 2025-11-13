using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class User
    {
        private int id;
        private string name = string.Empty;
        private int age;

        public int Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public int Age { get => age; set => age = value; }

        public User()
        {
        }

        public User(int id, string name, int age)
        {
            Id = id;
            Name = name;
            this.Age = age;
        }
    }
}