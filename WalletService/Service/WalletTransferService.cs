using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WalletService.Dtos;
using WalletService.Enums;
using WalletService.Helper;
using WalletService.Infrastructure.Interface;
using WalletService.Models;

namespace WalletService.Service
{
    public class WalletTransferService
    {
        private readonly IUserRepository _users;
        private readonly ITransactionRepository _transactions;
        private readonly UserLockProvider _locks;

        public WalletTransferService(
            IUserRepository users,
            ITransactionRepository transactions,
            UserLockProvider locks)
        {
            _users = users ?? throw new ArgumentNullException(nameof(users));
            _transactions = transactions ?? throw new ArgumentNullException(nameof(transactions));
            _locks = locks ?? throw new ArgumentNullException(nameof(locks));
        }

        public async Task<TransferResponse> TransferAsync(TransferRequest request, CancellationToken ct = default)
        {
            var (reqOk, reqErr) = TransferValidator.ValidateRequest(request);
            if (!reqOk) return TransferResponse.Fail(reqErr);

            var transaction = new Transaction
            {
                SenderId = request.SenderId,
                ReceiverId = request.ReceiverId,
                Amount = request.Amount,
                Status = TransactionStatus.Pending
            };

            using var _ = await _locks.AcquirePairAsync(request.SenderId, request.ReceiverId, ct);

            try
            {
                var sender = await _users.GetByIdAsync(request.SenderId);
                var receiver = await _users.GetByIdAsync(request.ReceiverId);

                var (busOk, busErr) = TransferValidator.ValidateUsers(sender, receiver, request);
                if (!busOk)
                {
                    transaction.Status = TransactionStatus.Failed;
                    transaction.FailureReason = busErr;
                    await _transactions.SaveAsync(transaction);
                    return TransferResponse.Fail(busErr);
                }

                sender.WalletBalance -= request.Amount;
                sender.TransferredToday += request.Amount;
                receiver.WalletBalance += request.Amount;

                transaction.Status = TransactionStatus.Completed;
                await _transactions.SaveAsync(transaction);

                return TransferResponse.Ok(transaction.TransactionId);
            }
            catch (Exception ex)
            {
                transaction.Status = TransactionStatus.Failed;
                transaction.FailureReason = ex.Message;
                await _transactions.SaveAsync(transaction);

                return TransferResponse.Fail("An unexpected error occurred. Please try again.");
            }
        }
    }
}
