using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace lb9kurs2
{
    public class RegistViewModel
    {
 
        public Student CurStudent { get; }

        public RegistViewModel(Student student)
        {
            CurStudent=student;
        }
        
    }
}
