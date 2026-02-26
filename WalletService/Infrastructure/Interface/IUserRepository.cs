using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WalletService.Models;

namespace WalletService.Infrastructure.Interface
{
    public interface IUserRepository
    {
        Task<User> GetByIdAsync(long userId);
    }
}
