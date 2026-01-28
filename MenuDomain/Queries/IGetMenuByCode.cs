using MenuDomain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MenuDomain.Queries
{
    public interface IGetMenuByCode
    {
        MenuModel Execute(int menuId);
    }
}
