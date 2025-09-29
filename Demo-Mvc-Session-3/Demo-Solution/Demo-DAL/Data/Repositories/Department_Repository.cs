using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Demo_DAL.Data.Context;

namespace Demo_DAL.Data.Repositories
{
    public class Department_Repository(ApplicationDbContext _context)
    {


        //private readonly ApplicationDbContext _context = context;
        //Priamry ctor
        //Cant use parameterless ctor because we make it primary



        //Repository Patterns
        //CRUD Operations
        //GetALL
        //GetById
        //Add
        //Update
        //Delete






        //inject Object Method
        //Ask clr to create object of ApplicationDbContext and pass it to this constructor

        //public Department_Repository(ApplicationDbContext context) 
        //{
        //    _context = context;
        //}



        public Department? GetById(int id)
        {
         
            var department = _context.Departments.Find(id);
            return department;
        }

    }
}
