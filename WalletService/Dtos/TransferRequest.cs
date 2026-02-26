using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WalletService.Dtos
{
    public class TransferRequest
    {
        public long SenderId { get; set; }
        public long ReceiverId { get; set; }
        public decimal Amount { get; set; }

    }
}
