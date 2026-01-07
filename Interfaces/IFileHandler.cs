using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wherer_house_managment_system.Interfaces
{
    public interface IFileHandler
    {
        void Save<T>(List<T> data, string path);
        List<T> Load<T>(string path);
    }
}
