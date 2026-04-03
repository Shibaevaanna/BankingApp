using BankingApp.Models;

namespace BankingApp.Services
{
    public interface IDataService
    {

        List<Account> GetUserAccounts(int clientId);
        List<Card> GetUserCards(int clientId);
        List<Loan> GetUserLoans(int clientId);
        List<Deposit> GetUserDeposits(int clientId);
        List<Transaction> GetUserTransactions(int clientId);
        List<FinancialAnalytic> GetUserAnalytics(int clientId);


        List<Client> GetAllClients();
        List<Account> GetAllAccounts();
        List<Transaction> GetAllTransactions();
        List<User> GetAllUsers();


        bool MakePayment(int fromAccountId, string toAccount, decimal amount, string description);
        bool MakeTransfer(int fromAccountId, int toAccountId, decimal amount, string description);


        Dictionary<string, decimal> GetExpenseAnalytics(int clientId);
    }
}
