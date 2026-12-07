using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace idexer_prg
{
     public class AppSetting
    {
        private List<string> _config = new();

        public void add(string name) => _config.Add(name);

        public string this[int index]
        {
            get => _config[index];
            set => _config[index] = value;
        }
    }
}
