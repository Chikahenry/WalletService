using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WalletService.Dtos;
using WalletService.Models;

namespace WalletService.Helper
{
    public static class TransferValidator
    {
        public static (bool ok, string reason) ValidateRequest(TransferRequest req)
        {
            if (req.Amount <= 0)
                return (false, "Transfer amount must be positive.");

            if (req.SenderId == req.ReceiverId)
                return (false, "Sender and receiver must be different accounts.");

            return (true, null);
        }

        public static (bool ok, string reason) ValidateUsers(User sender, User receiver,
                                                              TransferRequest req)
        {
            if (sender == null) return (false, $"Sender {req.SenderId} not found.");
            if (receiver == null) return (false, $"Receiver {req.ReceiverId} not found.");

            sender.ResetDailyLimitIfNewDay();

            if (sender.WalletBalance < req.Amount)
                return (false, $"Insufficient balance. Available: {sender.WalletBalance:C}.");

            if (sender.TransferredToday + req.Amount > sender.DailyTransferLimit)
            {
                var remaining = sender.DailyTransferLimit - sender.TransferredToday;
                return (false, $"Daily transfer limit exceeded. Remaining allowance: {remaining:C}.");
            }

            return (true, null);
        }
    }
}
