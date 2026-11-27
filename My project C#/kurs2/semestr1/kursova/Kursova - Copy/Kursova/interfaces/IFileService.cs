using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kursova.interfaces
{
    public interface IFileService<T>
    {
        Task<List<T>> LoadAsync();
        Task SaveAsync(List<T> data);
    }
}
